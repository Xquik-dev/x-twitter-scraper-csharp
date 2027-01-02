// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Moq.Protected;
using XTwitterScraper;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models;
using XTwitterScraper.Models.Account;
using XTwitterScraper.Models.Activity;
using XTwitterScraper.Models.Credits;
using XTwitterScraper.Models.Events;
using XTwitterScraper.Models.X.Accounts;
using Models = XTwitterScraper.Models;

namespace XTwitterScraper.Tests;

public class OpenApiParityAndErgonomicsTest : TestBase
{
    sealed class StubPaymentHandler(Func<PaymentChallenge, PaymentAuthorization?> resolve)
        : IPaymentHandler
    {
        public PaymentChallenge? LastChallenge { get; private set; }
        public int CallCount { get; private set; }

        public Task<PaymentAuthorization?> HandlePaymentRequiredAsync(
            PaymentChallenge challenge,
            CancellationToken cancellationToken = default
        )
        {
            this.CallCount++;
            this.LastChallenge = challenge;
            return Task.FromResult(resolve(challenge));
        }
    }

    static bool HasQueryPart(Uri uri, string part)
    {
        foreach (var segment in uri.Query.TrimStart('?').Split('&'))
        {
            if (string.Equals(segment, part, StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }

    static string ComputeHmacHex(string secret, string data)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
        {
            sb.Append(b.ToString("x2", CultureInfo.InvariantCulture));
        }
        return sb.ToString();
    }

    [Fact]
    public void PaymentRequiredException_CreatedFor402Status()
    {
        var ex = XTwitterScraperExceptionFactory.CreateApiException(
            HttpStatusCode.PaymentRequired,
            """{"error":"no_credits"}"""
        );
        var paymentEx = Assert.IsType<XTwitterScraperPaymentRequiredException>(ex);
        Assert.Equal(HttpStatusCode.PaymentRequired, paymentEx.StatusCode);
        Assert.Contains("no_credits", paymentEx.ResponseBody, StringComparison.Ordinal);

        var withInner = new XTwitterScraperPaymentRequiredException(
            new HttpRequestException("boom")
        )
        {
            StatusCode = HttpStatusCode.PaymentRequired,
            ResponseBody = "",
        };
        Assert.NotNull(withInner.InnerException);
    }

    [Fact]
    public async Task PaymentHandler_RetriesOnceWithPaymentHeadersAndRespectsDecline()
    {
        var calls = 0;
        string? seenSignature = null;
        Mock<HttpMessageHandler> handlerMock = new(MockBehavior.Strict);
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                (HttpRequestMessage req, CancellationToken _) =>
                {
                    calls++;
                    if (req.Headers.TryGetValues("PAYMENT-SIGNATURE", out var values))
                    {
                        seenSignature = string.Join(",", values);
                        return new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = new StringContent(
                                """{"success":true}""",
                                Encoding.UTF8,
                                "application/json"
                            ),
                        };
                    }

                    var paymentRequired = new HttpResponseMessage(HttpStatusCode.PaymentRequired)
                    {
                        Content = new StringContent(
                            """{"error":"no_credits"}""",
                            Encoding.UTF8,
                            "application/json"
                        ),
                    };
                    paymentRequired.Headers.TryAddWithoutValidation(
                        "PAYMENT-REQUIRED",
                        "base64-challenge"
                    );
                    paymentRequired.Headers.TryAddWithoutValidation(
                        "WWW-Authenticate",
                        "Payment method=\"tempo\""
                    );
                    return paymentRequired;
                }
            );

        var paymentHandler = new StubPaymentHandler(_ => new PaymentAuthorization
        {
            Headers = new Dictionary<string, string> { ["PAYMENT-SIGNATURE"] = "signed-proof" },
        });

        using var payingClient = new XTwitterScraperClient
        {
            BaseUrl = "http://127.0.0.1",
            HttpClient = new HttpClient(handlerMock.Object, disposeHandler: false),
            MaxRetries = 0,
            PaymentHandler = paymentHandler,
            MaxUsdPerCall = 0.05m,
        };
        Assert.Same(paymentHandler, payingClient.PaymentHandler);
        Assert.Equal(0.05m, payingClient.MaxUsdPerCall);

        var result = await payingClient.Account.ClearXIdentity(
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.Equal(2, calls);
        Assert.Equal(1, paymentHandler.CallCount);
        Assert.Equal("signed-proof", seenSignature);
        Assert.NotNull(paymentHandler.LastChallenge);
        Assert.Equal("base64-challenge", paymentHandler.LastChallenge.PaymentRequiredHeader);
        Assert.Contains(
            "tempo",
            paymentHandler.LastChallenge.WwwAuthenticateHeader,
            StringComparison.Ordinal
        );
        Assert.Equal(0.05m, paymentHandler.LastChallenge.MaxUsdPerCall);
        result.Validate();

        var decliningHandler = new StubPaymentHandler(_ => null);
        using var decliningClient = new XTwitterScraperClient
        {
            BaseUrl = "http://127.0.0.1",
            HttpClient = new HttpClient(handlerMock.Object, disposeHandler: false),
            MaxRetries = 0,
            PaymentHandler = decliningHandler,
        };

        var ex = await Assert.ThrowsAsync<XTwitterScraperPaymentRequiredException>(() =>
            decliningClient.Account.ClearXIdentity(new(), TestContext.Current.CancellationToken)
        );
        Assert.Equal(HttpStatusCode.PaymentRequired, ex.StatusCode);
        Assert.Equal(1, decliningHandler.CallCount);
    }

    [Fact]
    public void WebhookSignature_VerifiesRawAndTimestampedSignatures()
    {
        const string secret = "whsec_test_secret";
        const string payload = """{"event":"tweet.new","id":"1"}""";
        const string timestamp = "1735776000000";
        const string nonce = "0123456789abcdef0123456789abcdef";

        var rawDigest = ComputeHmacHex(secret, payload);
        Assert.True(WebhookSignature.Verify(payload, $"sha256={rawDigest}", secret));
        Assert.True(WebhookSignature.Verify(payload, rawDigest, secret));
        Assert.True(
            WebhookSignature.Verify(payload, $"SHA256={rawDigest.ToUpperInvariant()}", secret)
        );
        Assert.True(
            WebhookSignature.Verify(
                Encoding.UTF8.GetBytes(payload).AsSpan(),
                $"sha256={rawDigest}",
                secret
            )
        );

        var deliveryDigest = ComputeHmacHex(secret, $"{timestamp}.{nonce}.{payload}");
        Assert.True(
            WebhookSignature.Verify(payload, $"sha256={deliveryDigest}", secret, timestamp, nonce)
        );
        Assert.True(
            WebhookSignature.Verify(
                Encoding.UTF8.GetBytes(payload).AsSpan(),
                $"sha256={deliveryDigest}",
                secret,
                timestamp,
                nonce
            )
        );

        Assert.False(WebhookSignature.Verify(payload, "sha256=" + new string('0', 64), secret));
        Assert.False(WebhookSignature.Verify(payload, "short", secret));
        Assert.False(WebhookSignature.Verify(payload, "", secret));
        Assert.False(WebhookSignature.Verify(payload, $"sha256={rawDigest}", ""));
        Assert.False(WebhookSignature.Verify((string)null!, $"sha256={rawDigest}", secret));
        Assert.False(
            WebhookSignature.Verify(payload, $"sha256={deliveryDigest}", secret, "", nonce)
        );
        Assert.False(
            WebhookSignature.Verify(payload, $"sha256={deliveryDigest}", secret, timestamp, "")
        );
        Assert.False(
            WebhookSignature.Verify(
                (string)null!,
                $"sha256={deliveryDigest}",
                secret,
                timestamp,
                nonce
            )
        );
    }

    [Fact]
    public async Task CursorAutoPaginators_IterateAcrossPagesAndStopOnStalledCursor()
    {
        Mock<HttpMessageHandler> handlerMock = new(MockBehavior.Strict);
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(
                (HttpRequestMessage req, CancellationToken _) =>
                {
                    var path = req.RequestUri!.AbsolutePath;
                    string json;
                    if (path.EndsWith("/events", StringComparison.Ordinal))
                    {
                        var page2 = HasQueryPart(req.RequestUri, "cursor=e2");
                        json = page2
                            ? """{"events":[{"id":"ev2","data":{},"monitorId":"m1","monitorType":"account","occurredAt":"2027-01-01T00:00:00Z","type":"tweet.new"}],"hasMore":false}"""
                            : """{"events":[{"id":"ev1","data":{},"monitorId":"m1","monitorType":"account","occurredAt":"2027-01-01T00:00:00Z","type":"tweet.new"}],"hasMore":true,"nextCursor":"e2"}""";
                    }
                    else if (
                        path.EndsWith("/followers", StringComparison.Ordinal)
                        || path.EndsWith("/following", StringComparison.Ordinal)
                    )
                    {
                        var page2 = HasQueryPart(req.RequestUri, "cursor=u2");
                        json = page2
                            ? """{"users":[{"id":"2","username":"bob","name":"Bob"}],"has_next_page":false,"next_cursor":""}"""
                            : """{"users":[{"id":"1","username":"alice","name":"Alice"}],"has_next_page":true,"next_cursor":"u2"}""";
                    }
                    else
                    {
                        var page2 = HasQueryPart(req.RequestUri, "cursor=t2");
                        json = page2
                            ? """{"tweets":[{"id":"20","bookmarkCount":0,"likeCount":1,"quoteCount":0,"replyCount":0,"retweetCount":0,"text":"second","viewCount":5}],"has_next_page":true,"next_cursor":"t2"}"""
                            : """{"tweets":[{"id":"10","bookmarkCount":0,"likeCount":1,"quoteCount":0,"replyCount":0,"retweetCount":0,"text":"first","viewCount":5}],"has_next_page":true,"next_cursor":"t2","complete":false}""";
                    }

                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(json, Encoding.UTF8, "application/json"),
                    };
                }
            );

        using var pagedClient = new XTwitterScraperClient
        {
            BaseUrl = "http://127.0.0.1",
            HttpClient = new HttpClient(handlerMock.Object, disposeHandler: false),
            MaxRetries = 0,
        };

        var searchIds = new List<string>();
        await foreach (
            var tweet in pagedClient.X.Tweets.SearchAutoPaginate(
                new() { Q = "xquik" },
                TestContext.Current.CancellationToken
            )
        )
        {
            searchIds.Add(tweet.ID);
        }
        Assert.Equal(["10", "20"], searchIds);

        var replyIds = new List<string>();
        await foreach (
            var tweet in pagedClient.X.Tweets.GetRepliesAutoPaginate(
                new() { ID = "99" },
                TestContext.Current.CancellationToken
            )
        )
        {
            replyIds.Add(tweet.ID);
        }
        Assert.Equal(["10", "20"], replyIds);

        var quoteIds = new List<string>();
        await foreach (
            var tweet in pagedClient.X.Tweets.GetQuotesAutoPaginate(
                new() { ID = "99" },
                TestContext.Current.CancellationToken
            )
        )
        {
            quoteIds.Add(tweet.ID);
        }
        Assert.Equal(["10", "20"], quoteIds);

        var userTweetIds = new List<string>();
        await foreach (
            var tweet in pagedClient.X.Users.RetrieveTweetsAutoPaginate(
                new() { ID = "42" },
                TestContext.Current.CancellationToken
            )
        )
        {
            userTweetIds.Add(tweet.ID);
        }
        Assert.Equal(["10", "20"], userTweetIds);

        var followerIds = new List<string>();
        await foreach (
            var user in pagedClient.X.Users.RetrieveFollowersAutoPaginate(
                new() { ID = "42" },
                TestContext.Current.CancellationToken
            )
        )
        {
            followerIds.Add(user.ID);
        }
        Assert.Equal(["1", "2"], followerIds);

        var followingIds = new List<string>();
        await foreach (
            var user in pagedClient.X.Users.RetrieveFollowingAutoPaginate(
                new() { ID = "42" },
                TestContext.Current.CancellationToken
            )
        )
        {
            followingIds.Add(user.ID);
        }
        Assert.Equal(["1", "2"], followingIds);

        var eventIds = new List<string>();
        await foreach (
            var ev in pagedClient.Events.ListAutoPaginate(
                null,
                TestContext.Current.CancellationToken
            )
        )
        {
            eventIds.Add(ev.ID);
        }
        Assert.Equal(["ev1", "ev2"], eventIds);

        var terminalPage = new CursorPage<string>(
            ["a"],
            hasMore: false,
            nextCursor: null,
            (_, _) => throw new InvalidOperationException()
        );
        Assert.False(terminalPage.HasNext());
        Assert.Null(terminalPage.NextCursor);
        terminalPage.Validate();
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            terminalPage.Next(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task EventService_StreamEvents_ParsesTypedSseFrames()
    {
        var ssePayload =
            "\uFEFF: keepalive\n\n"
            + "id: ev1\n"
            + "event: tweet.new\n"
            + """data: {"id":"ev1","data":{},"monitorId":"m1","monitorType":"account","occurredAt":"2027-01-01T00:00:00Z","type":"tweet.new"}"""
            + "\n\n"
            + "id: bad\0id\n"
            + "ignoredfield\n"
            + "data: {\"id\":\"ev2\",\n"
            + "data: \"data\":{},\"monitorId\":\"m1\",\"monitorType\":\"account\",\"occurredAt\":\"2027-01-01T00:01:00Z\",\"type\":\"tweet.new\"}";

        Mock<HttpMessageHandler> handlerMock = new(MockBehavior.Strict);
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(() =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ssePayload, Encoding.UTF8, "text/event-stream"),
                }
            );

        using var streamClient = new XTwitterScraperClient
        {
            BaseUrl = "http://127.0.0.1",
            HttpClient = new HttpClient(handlerMock.Object, disposeHandler: false),
            ResponseValidation = true,
            MaxRetries = 0,
        };

        var received = new List<Event>();
        await foreach (
            var ev in streamClient.Events.StreamEvents(null, TestContext.Current.CancellationToken)
        )
        {
            received.Add(ev);
        }

        Assert.Equal(2, received.Count);
        Assert.Equal("ev1", received[0].ID);
        Assert.Equal("ev2", received[1].ID);
    }

    [Fact]
    public void OpenApiParityModels_RoundTripAndValidate()
    {
        var clearParams = new AccountClearXIdentityParams();
        Assert.True(clearParams.Equals(new AccountClearXIdentityParams(clearParams)));
        Assert.False(clearParams.Equals(null));
        Assert.Equal(0, clearParams.GetHashCode());
        Assert.Contains(
            "/account/x-identity",
            clearParams.Url(new()).ToString(),
            StringComparison.Ordinal
        );

        var clearResponse = new AccountClearXIdentityResponse();
        clearResponse.Validate();
        Assert.Equal(clearResponse, new AccountClearXIdentityResponse(clearResponse));

        var rates = new MonitorBillingCreditsPerMonitorHour
        {
            Account = "40",
            Keyword = "60",
            Post = "40",
        };
        rates.Validate();
        Assert.Equal(rates, new MonitorBillingCreditsPerMonitorHour(rates));

        var topup = new CreditTopupBalanceResponse
        {
            RedirectUrl = "https://xquik.com/topup/1",
            Url = "https://xquik.com/topup/1",
            StatusUrl = "https://xquik.com/api/v1/credits/topup/status?session_id=1",
            Status = Status.Processing,
            PollAfterSeconds = 2,
            MaxPollAttempts = 5,
            GrantVisible = false,
        };
        topup.Validate();
        Assert.Equal(2, topup.PollAfterSeconds);

        var topupStatus = new CreditRetrieveTopupStatusResponse
        {
            Status = Status.Paid,
            PollAfterSeconds = null,
            MaxPollAttempts = 0,
            GrantVisible = true,
        };
        topupStatus.Validate();
        Assert.Null(topupStatus.PollAfterSeconds);

        var reauth = new AccountReauthParams { Password = "pw", ManualUnlockConfirmed = true };
        Assert.True(reauth.ManualUnlockConfirmed);

        ApiEnum<string, ActivityListParamsFormat> actFmt = ActivityListParamsFormat.Html;
        actFmt.Validate();
        ApiEnum<string, Models::Draws.Format> drawFmt = Models::Draws.Format.Html;
        drawFmt.Validate();
        ApiEnum<string, Models::Extractions.Format> extFmt = Models::Extractions.Format.Html;
        extFmt.Validate();

        var insights = JsonSerializer.Deserialize<TweetInsights>(
            """{"tweetId":"1","authorId":null,"authorUserName":null,"createdAt":null,"ageHours":null,"metrics":{"likes":null,"replies":0,"reposts":null,"quotes":0,"bookmarks":null,"views":null},"engagements":null,"engagementsPerHour":null,"engagementPerView":null,"engagementRate":null,"amplification":null,"conversation":null}""",
            ModelBase.SerializerOptions
        );
        Assert.NotNull(insights);
        insights.Validate();
        Assert.Null(insights.Engagements);
        Assert.Null(insights.Metrics.Likes);

        var metric = JsonSerializer.Deserialize<CommunityAnalyticsMetric>(
            """{"count":null,"changePercent":12.5}""",
            ModelBase.SerializerOptions
        );
        Assert.NotNull(metric);
        metric.Validate();
        Assert.Null(metric.Count);

        var billing = new XWriteActionBilling
        {
            Status = XWriteActionBillingStatus.Charged,
            Charged = true,
            PlannedCredits = "30",
            ChargedCredits = "40",
            SignInCredits = "10",
        };
        billing.Validate();

        var target = new XWriteActionTarget
        {
            Type = XWriteActionTargetType.User,
            ID = "1",
            Username = "alice",
            Name = "Alice",
            ProfilePicture = "https://example.com/a.jpg",
            IsBlueVerified = true,
            VerifiedType = "Business",
            AffiliatesHighlightedLabel = new(),
        };
        target.Validate();

        var tweetBilling = new Models::X.Tweets.Billing
        {
            Status = Models::X.Tweets.Status.Charged,
            Charged = true,
            PlannedCredits = "30",
            ChargedCredits = "40",
            SignInCredits = "10",
        };
        tweetBilling.Validate();

        var tweetTarget = new Models::X.Tweets.Target
        {
            Type = Models::X.Tweets.TargetType.User,
            ID = "1",
            Username = "alice",
            Name = "Alice",
            ProfilePicture = "https://example.com/a.jpg",
            IsBlueVerified = true,
            VerifiedType = "Business",
            AffiliatesHighlightedLabel = new(),
        };
        tweetTarget.Validate();

        var follower = JsonSerializer.Deserialize<AuditedFollower>(
            """{"class":"likelyReal","followers":10,"following":5,"id":"1","likes":0,"name":"A","position":1,"posts":1,"score":10,"signals":[],"userName":"a","unknownCounts":["followers","following","likes","posts"]}""",
            ModelBase.SerializerOptions
        );
        Assert.NotNull(follower);
        follower.Validate();
        Assert.Equal(4, follower.UnknownCounts!.Count);

        var signal = JsonSerializer.Deserialize<FollowerAuditSignals>(
            """{"count":0,"id":"s1","percent":0,"points":0,"unknownCounts":["followers","following","likes","listed","posts"]}""",
            ModelBase.SerializerOptions
        );
        Assert.NotNull(signal);
        signal.Validate();
        Assert.Equal(5, signal.UnknownCounts!.Count);

        var detail = JsonSerializer.Deserialize<Models::X.Tweets.TweetDetail>(
            """{"id":"1","bookmarkCount":0,"likeCount":1,"quoteCount":0,"replyCount":0,"retweetCount":0,"text":"hi","viewCount":2,"isCopy":true,"failedFields":["author.followers"]}""",
            ModelBase.SerializerOptions
        );
        Assert.NotNull(detail);
        detail.Validate();
        Assert.True(detail.IsCopy);
        Assert.Equal(["author.followers"], detail.FailedFields);

        var profile = new UserProfile
        {
            ID = "1",
            Name = "Alice",
            Username = "alice",
            FailedFields = ["followers"],
        };
        profile.Validate();
        Assert.Equal(["followers"], profile.FailedFields);

        var structured = new StructuredError
        {
            Code = Code.WindowUnread,
            Message = "Unread",
            Type = Models::Type.ApiError,
            RetryAfter = 60,
        };
        structured.Validate();
        Assert.Equal(60, structured.RetryAfter);

        Assert.Equal(177, (int)LegacyErrorCode.WindowUnread);
        Assert.Equal(178, (int)LegacyErrorCode.XDmEncryptionRequired);
        Assert.Equal(179, (int)LegacyErrorCode.XDmPasscodeRequired);
        Assert.Equal(180, (int)LegacyErrorCode.XNoFreeConnection);
        Assert.Equal(177, (int)Code.WindowUnread);
        Assert.Equal(178, (int)Code.XDmEncryptionRequired);
        Assert.Equal(179, (int)Code.XDmPasscodeRequired);
        Assert.Equal(180, (int)Code.XNoFreeConnection);

        LegacyErrorCode[] legacyCodes =
        [
            LegacyErrorCode.WindowUnread,
            LegacyErrorCode.XDmEncryptionRequired,
            LegacyErrorCode.XDmPasscodeRequired,
            LegacyErrorCode.XNoFreeConnection,
        ];
        foreach (var code in legacyCodes)
        {
            ApiEnum<string, LegacyErrorCode> wrapped = code;
            wrapped.Validate();
            var roundtripped = JsonSerializer.Deserialize<ApiEnum<string, LegacyErrorCode>>(
                JsonSerializer.Serialize(wrapped, ModelBase.SerializerOptions),
                ModelBase.SerializerOptions
            );
            Assert.Equal(wrapped, roundtripped);
        }

        Code[] structuredCodes =
        [
            Code.WindowUnread,
            Code.XDmEncryptionRequired,
            Code.XDmPasscodeRequired,
            Code.XNoFreeConnection,
        ];
        foreach (var code in structuredCodes)
        {
            ApiEnum<string, Code> wrapped = code;
            wrapped.Validate();
            var roundtripped = JsonSerializer.Deserialize<ApiEnum<string, Code>>(
                JsonSerializer.Serialize(wrapped, ModelBase.SerializerOptions),
                ModelBase.SerializerOptions
            );
            Assert.Equal(wrapped, roundtripped);
        }
    }
}

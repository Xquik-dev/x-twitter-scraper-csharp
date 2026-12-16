// SPDX-FileCopyrightText: 2026 Xquik contributors
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Text.Json;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models;
using XTwitterScraper.Models.Drafts;
using XTwitterScraper.Models.Events;
using XTwitterScraper.Models.Monitors.Keywords;
using XTwitterScraper.Models.X.AccountConnectionAttempts;
using XTwitterScraper.Models.X.AccountConnectionChallenges;
using XTwitterScraper.Models.X.Accounts;

namespace XTwitterScraper.Tests.Models;

public class MonitorAndAccountResponsesTest
{
    static T Read<T>(string json)
        where T : ModelBase
    {
        var model = JsonSerializer.Deserialize<T>(json, ModelBase.SerializerOptions);
        Assert.NotNull(model);
        model.Validate();
        return model;
    }

    [Fact]
    public void ListPreservesTheTimeOfTheLastDraftEdit()
    {
        var page = Read<DraftListResponse>(
            """{"drafts":[{"id":"42","text":"Revised","createdAt":"2025-01-15T12:00:00Z","updatedAt":"2025-01-16T09:30:00Z"}],"hasMore":false}"""
        );

        Assert.Equal(
            DateTimeOffset.Parse("2025-01-16T09:30:00Z"),
            Assert.Single(page.Drafts).UpdatedAt
        );
    }

    [Fact]
    public void PostEventIdentifiesTheMonitoredPostAndItsAuthor()
    {
        var detail = Read<EventDetail>(
            """{"id":"42","type":"post.reply.new","monitorId":"10","monitorType":"post","postId":"20","postUrl":"https://x.com/nasa/status/20","authorId":"11348282","authorUsername":"nasa","occurredAt":"2026-12-01T10:00:00Z","data":{}}"""
        );

        Assert.Equal("20", detail.PostID);
        Assert.Equal("https://x.com/nasa/status/20", detail.PostUrl);
        Assert.Equal("11348282", detail.AuthorID);
        Assert.Equal("nasa", detail.AuthorUsername);
    }

    [Fact]
    public void KeywordSubscriptionsAcceptPostEventsAndRejectAccountChanges()
    {
        var create = new KeywordCreateParams
        {
            Query = "space",
            EventTypes = [EventType.TweetNew, EventType.TweetReply],
        };
        Assert.Equal("tweet.reply", create.RawBodyData["eventTypes"][1].GetString());
        var monitor = Read<KeywordRetrieveResponse>(
            """{"id":"21","query":"space","eventTypes":["tweet.reply"],"isActive":true,"createdAt":"2026-01-01T10:00:00Z","nextBillingAt":"2026-01-01T11:00:00Z"}"""
        );
        Assert.Equal(EventType.TweetReply, Assert.Single(monitor.EventTypes).Value());
        Assert.Throws<XTwitterScraperInvalidDataException>(() =>
            new KeywordCreateParams { Query = "space", EventTypes = [] }
        );
        Assert.Throws<XTwitterScraperInvalidDataException>(() =>
            new KeywordUpdateParams { EventTypes = [EventType.ProfileBioChanged] }
        );
    }

    [Fact]
    public void EachEmailChallengeExposesTheIdToSubmit()
    {
        const string wire =
            """{"object":"x_account_connection_challenge","status":"requires_email_code","id":"xch_1","challengeId":"xch_1","username":"sample","message":"Enter the code","expiresAt":"2026-12-01T10:00:00Z"}""";
        Assert.True(
            Read<AccountCreateResponse>(wire).TryPickXAccountConnectionChallenge(out var create)
        );
        Assert.True(
            Read<AccountReauthResponse>(wire).TryPickXAccountConnectionChallenge(out var reauth)
        );
        Assert.True(
            Read<AccountConnectionAttemptRetrieveResponse>(wire)
                .TryPickRequiresEmailCode(out var attempt)
        );
        Assert.True(
            Read<AccountConnectionChallengeSubmitResponse>(wire)
                .TryPickXAccountConnectionChallenge(out var submit)
        );
        Assert.Equal("xch_1", create.ChallengeID);
        Assert.Equal("xch_1", reauth.ChallengeID);
        Assert.Equal("xch_1", attempt.ChallengeID);
        Assert.Equal("xch_1", submit.ChallengeID);
    }

    [Fact]
    public void OnlyFailuresWithACooldownSpecifyAWait()
    {
        var timed = Read<AccountConnectionAttemptRetrieveResponse>(
            """{"object":"x_account_connection_attempt","status":"failed","id":"xatt_1","error":"login_cooldown","retryable":true,"retryAfterMs":300000}"""
        );
        var final = Read<AccountConnectionAttemptRetrieveResponse>(
            """{"object":"x_account_connection_attempt","status":"failed","id":"xatt_2","error":"login_failed","retryable":false}"""
        );

        Assert.True(timed.TryPickFailed(out var retry));
        Assert.Equal(300000L, retry.RetryAfterMs);
        Assert.True(final.TryPickFailed(out var failure));
        Assert.Null(failure.RetryAfterMs);
    }

    [Fact]
    public void CursorErrorsPreserveTheParameterAndStructuredGuidance()
    {
        var plain = Read<Error>(
            """{"error":"unsupported_cursor_parameter","parameter":"offset","required":["cursor"]}"""
        );
        Assert.True(plain.ErrorValue.TryPickLegacyErrorCode(out var code));
        Assert.Equal(LegacyErrorCode.UnsupportedCursorParameter, code.Value());
        Assert.Equal("offset", plain.Parameter);
        Assert.Equal("cursor", Assert.Single(plain.Required!));

        var response = Read<Error>(
            """{"error":{"code":"unsupported_cursor_parameter","type":"invalid_request_error","message":"Unknown parameter","reason":"offset","next_step":"Send cursor."}}"""
        );
        Assert.True(response.ErrorValue.TryPickStructured(out var error));
        Assert.Equal(Code.UnsupportedCursorParameter, error.Code.Value());
        Assert.Equal("offset", error.Reason);
        Assert.Equal("Send cursor.", error.NextStep);
    }

    [Fact]
    public void ValidationErrorsExposeSuggestedFieldsAndSkippedEntries()
    {
        var fields = Read<Error>(
            """{"error":"unknown_field","allowedFields":["author.username"],"fieldErrors":[{"code":"unknown_field","field":"author.usrname","path":"query.fields","message":"Unknown field","suggestion":"author.username"}]}"""
        );
        Assert.Equal("author.username", Assert.Single(fields.AllowedFields!));
        Assert.Equal("author.username", Assert.Single(fields.FieldErrors!).Suggestion);

        var batch = Read<Error>(
            """{"error":"invalid_tweet_id","skipped":[{"entry":"x.com/nasa","reason":"Profile URL"}]}"""
        );
        Assert.Equal("x.com/nasa", Assert.Single(batch.Skipped!).Entry);
    }
}

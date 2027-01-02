// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Moq.Protected;
using XTwitterScraper;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Tests;

public class IdempotencyTest : TestBase
{
    static readonly Regex UuidV4 = new(
        "^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$",
        RegexOptions.Compiled
    );

    static XTwitterScraperClient ClientWithHandler(HttpMessageHandler handler, int maxRetries = 2) =>
        new()
        {
            BaseUrl = "http://localhost",
            HttpClient = new HttpClient(handler),
            MaxRetries = maxRetries,
        };

    record class BlankParams : ParamsBase
    {
        internal override void AddHeadersToRequest(
            HttpRequestMessage _request,
            ClientOptions _options
        ) { }

        public override Uri Url(ClientOptions _options)
        {
            return new Uri("http://localhost/draws");
        }
    }

    record class ExplicitKeyParams(string Key) : ParamsBase
    {
        internal override void AddHeadersToRequest(
            HttpRequestMessage request,
            ClientOptions _options
        )
        {
            request.Headers.TryAddWithoutValidation("idempotency-key", Key);
        }

        public override Uri Url(ClientOptions _options)
        {
            return new Uri("http://localhost/draws");
        }
    }

    [Fact]
    public async Task GeneratesDistinctUuid4KeysForWritesAndOmitsForSafeMethods()
    {
        List<string?> seenKeys = [];
        Mock<HttpMessageHandler> handlerMock = new(MockBehavior.Strict);
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>(
                (req, _) =>
                {
                    seenKeys.Add(
                        req.Headers.TryGetValues("Idempotency-Key", out var values)
                            ? values.FirstOrDefault()
                            : null
                    );
                }
            )
            .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.OK));

        using var client = ClientWithHandler(handlerMock.Object, maxRetries: 0);
        HttpMethod[] methods =
        [
            HttpMethod.Get,
            HttpMethod.Head,
            HttpMethod.Options,
            HttpMethod.Trace,
            HttpMethod.Post,
            HttpMethod.Put,
            HttpMethod.Patch,
            HttpMethod.Delete,
        ];

        foreach (var method in methods)
        {
            using var response = await client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = method, Params = new() },
                TestContext.Current.CancellationToken
            );
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        for (var i = 0; i < 4; i++)
        {
            Assert.Null(seenKeys[i]);
        }

        var writeKeys = seenKeys.Skip(4).ToList();
        Assert.All(
            writeKeys,
            key =>
            {
                Assert.NotNull(key);
                Assert.Matches(UuidV4, key);
            }
        );
        Assert.Equal(4, writeKeys.Distinct().Count());
    }

    [Fact]
    public async Task ReusesSameUuid4IdempotencyKeyAcrossRetries()
    {
        List<string?> seenKeys = [];
        var attempts = 0;
        Mock<HttpMessageHandler> handlerMock = new(MockBehavior.Strict);
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .Callback<HttpRequestMessage, CancellationToken>(
                (req, _) =>
                {
                    seenKeys.Add(
                        req.Headers.TryGetValues("Idempotency-Key", out var values)
                            ? values.FirstOrDefault()
                            : null
                    );
                }
            )
            .ReturnsAsync(() =>
            {
                attempts++;
                if (attempts == 1)
                {
                    var retryable = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
                    retryable.Headers.Add("Retry-After-Ms", "1");
                    return retryable;
                }
                return new HttpResponseMessage(HttpStatusCode.OK);
            });

        using var client = ClientWithHandler(handlerMock.Object, maxRetries: 2);
        using var response = await client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Post, Params = new() },
            TestContext.Current.CancellationToken
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, seenKeys.Count);
        Assert.NotNull(seenKeys[0]);
        Assert.Matches(UuidV4, seenKeys[0]);
        Assert.Equal(seenKeys[0], seenKeys[1]);
    }

    [Fact]
    public async Task PreservesCallerIdempotencyKeyAndStopsOnConflict()
    {
        string? seenKey = null;
        var conflictAttempts = 0;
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
                    if (req.Headers.TryGetValues("Idempotency-Key", out var values))
                    {
                        var key = values.FirstOrDefault();
                        if (key == "caller-key-1")
                        {
                            seenKey = key;
                            return new HttpResponseMessage(HttpStatusCode.OK);
                        }
                    }

                    conflictAttempts++;
                    var conflict = new HttpResponseMessage(HttpStatusCode.Conflict);
                    conflict.Headers.Add("X-Should-Retry", "false");
                    return conflict;
                }
            );

        using var client = ClientWithHandler(handlerMock.Object, maxRetries: 2);
        using var okResponse = await client.WithRawResponse.Execute(
            new HttpRequest<ExplicitKeyParams>
            {
                Method = HttpMethod.Post,
                Params = new("caller-key-1"),
            },
            TestContext.Current.CancellationToken
        );
        Assert.Equal(HttpStatusCode.OK, okResponse.StatusCode);
        Assert.Equal("caller-key-1", seenKey);

        await Assert.ThrowsAsync<XTwitterScraperConflictException>(async () =>
        {
            await client.WithRawResponse.Execute(
                new HttpRequest<BlankParams> { Method = HttpMethod.Post, Params = new() },
                TestContext.Current.CancellationToken
            );
        });
        Assert.Equal(1, conflictAttempts);
    }
}

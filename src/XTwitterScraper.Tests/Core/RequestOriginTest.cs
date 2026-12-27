// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models.Drafts;

namespace XTwitterScraper.Tests.Core;

public class RequestOriginTest
{
    [Theory]
    [InlineData("http://127.0.0.1:8443/drafts")]
    [InlineData("https://localhost:8443/drafts")]
    [InlineData("https://127.0.0.1:8444/drafts")]
    [InlineData("//localhost:8443/drafts")]
    [InlineData("//127.0.0.1:8443/drafts")]
    [InlineData("/drafts")]
    public async Task RejectsUntrustedTargetsBeforeAddingHeadersOrSending(string target)
    {
        using var handler = new RecordingHandler();
        using var client = Client(handler, "https://127.0.0.1:8443/api/");
        var parameters = new TargetParams(target);
        var token = TestContext.Current.CancellationToken;

        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            client.Drafts.WithRawResponse.List(parameters, token)
        );
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<DraftListParams> { Method = HttpMethod.Get, Params = parameters },
                token
            )
        );

        Assert.False(parameters.HeadersAdded);
        Assert.Equal(0, handler.RequestCount);
    }

    [Theory]
    [InlineData("https://LOCALHOST/api/", "https://localhost:443/drafts")]
    [InlineData("https://bücher.test/api/", "https://xn--bcher-kva.test/drafts")]
    [InlineData("http://127.0.0.1:8080/api/", "http://127.0.0.1:8080/drafts")]
    public async Task AcceptsTheConfiguredOrigin(string baseUrl, string target)
    {
        using var handler = new RecordingHandler();
        using var client = Client(handler, baseUrl);
        using var response = await client.Drafts.WithRawResponse.List(
            new TargetParams(target),
            TestContext.Current.CancellationToken
        );

        var sent = Assert.IsType<HttpRequestMessage>(response.RawMessage.RequestMessage);
        Assert.Equal(new Uri(target), sent.RequestUri);
        Assert.Equal("test-key", Assert.Single(sent.Headers.GetValues("x-api-key")));
        Assert.Equal("Bearer test-token", sent.Headers.Authorization?.ToString());
        Assert.Equal(1, handler.RequestCount);
    }

    static XTwitterScraperClient Client(RecordingHandler handler, string baseUrl) =>
        new()
        {
            BaseUrl = baseUrl,
            ApiKey = "test-key",
            BearerToken = "test-token",
            HttpClient = new HttpClient(handler) { BaseAddress = new Uri("https://localhost/") },
        };

    sealed record TargetParams(string Target) : DraftListParams
    {
        public bool HeadersAdded { get; private set; }

        public override Uri Url(ClientOptions options) => new(Target, UriKind.RelativeOrAbsolute);

        internal override void AddHeadersToRequest(
            HttpRequestMessage request,
            ClientOptions options
        )
        {
            base.AddHeadersToRequest(request, options);
            HeadersAdded = true;
        }
    }

    sealed class RecordingHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            RequestCount++;
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK) { RequestMessage = request }
            );
        }
    }
}

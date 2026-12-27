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
    const string BaseUrl = "https://127.0.0.1:8443/api/";
    const string DraftsUrl = "https://127.0.0.1:8443/drafts";

    [Theory]
    [InlineData(BaseUrl, "http://127.0.0.1:8443/drafts")]
    [InlineData(BaseUrl, "https://localhost:8443/drafts")]
    [InlineData(BaseUrl, "https://127.0.0.1:8444/drafts")]
    [InlineData(BaseUrl, "//localhost:8443/drafts")]
    [InlineData(BaseUrl, "//127.0.0.1:8443/drafts")]
    [InlineData(BaseUrl, "/drafts")]
    [InlineData(BaseUrl, null)]
    [InlineData(BaseUrl, "https://user:pass@127.0.0.1:8443/drafts")]
    [InlineData(BaseUrl, "https://attacker@127.0.0.1:8443/drafts")]
    [InlineData(BaseUrl, "https://:secret@127.0.0.1:8443/drafts")]
    [InlineData(BaseUrl, "https://@127.0.0.1:8443/drafts")]
    [InlineData("https://user:pass@127.0.0.1:8443/api/", DraftsUrl)]
    [InlineData("https://attacker@127.0.0.1:8443/api/", DraftsUrl)]
    [InlineData("https://:secret@127.0.0.1:8443/api/", DraftsUrl)]
    [InlineData("https://@127.0.0.1:8443/api/", DraftsUrl)]
    [InlineData("ftp://127.0.0.1/api/", "ftp://127.0.0.1/drafts")]
    [InlineData("file:///api/", "file:///drafts")]
    public async Task RejectsUntrustedTargetsBeforeBuildingTheRequest(
        string baseUrl,
        string? target
    )
    {
        using var handler = new RecordingHandler();
        using var client = Client(handler, baseUrl);
        var parameters = new TargetParams(target) { Text = "test-draft" };
        var token = TestContext.Current.CancellationToken;

        var serviceError = await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            client.Drafts.WithRawResponse.Create(parameters, token)
        );
        var rawError = await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            client.WithRawResponse.Execute(
                new HttpRequest<DraftCreateParams>
                {
                    Method = HttpMethod.Post,
                    Params = parameters,
                },
                token
            )
        );

        Assert.Equal(
            "Request URI must match the configured base URL origin.",
            serviceError.Message
        );
        Assert.Equal(serviceError.Message, rawError.Message);
        Assert.False(parameters.BodyBuilt);
        Assert.False(parameters.HeadersAdded);
        Assert.Equal(0, handler.RequestCount);
    }

    [Theory]
    [InlineData("https://LOCALHOST/api/", "https://localhost:443/drafts")]
    [InlineData("https://bücher.test/api/", "https://xn--bcher-kva.test/drafts")]
    [InlineData("http://127.0.0.1:8080/api/", "http://127.0.0.1:8080/drafts")]
    [InlineData(BaseUrl, "https://127.0.0.1:8443/@drafts?name=user@example.test")]
    public async Task AcceptsTheConfiguredOrigin(string baseUrl, string target)
    {
        using var handler = new RecordingHandler();
        using var client = Client(handler, baseUrl);
        var parameters = new TargetParams(target) { Text = "test-draft" };
        using var response = await client.Drafts.WithRawResponse.Create(
            parameters,
            TestContext.Current.CancellationToken
        );

        Assert.True(parameters.BodyBuilt);
        Assert.True(parameters.HeadersAdded);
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

    sealed record TargetParams(string? Target) : DraftCreateParams
    {
        public bool BodyBuilt { get; private set; }
        public bool HeadersAdded { get; private set; }

        public override Uri Url(ClientOptions options) =>
            Target is null ? null! : new Uri(Target, UriKind.RelativeOrAbsolute);

        internal override HttpContent? BodyContent()
        {
            BodyBuilt = true;
            return base.BodyContent();
        }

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

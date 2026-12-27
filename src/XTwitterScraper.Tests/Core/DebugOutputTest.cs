// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models.Drafts;

namespace XTwitterScraper.Tests.Core;

[CollectionDefinition(DisableParallelization = true)]
public class ConsoleCaptureCollection { }

[Collection<ConsoleCaptureCollection>]
public class DebugOutputTest
{
    [Fact]
    public async Task RequestsRetriesStreamsAndErrorsStaySilent()
    {
        using var handler = new RetryHandler();
        ClientOptions options = new()
        {
            BaseUrl = "http://127.0.0.1/private-path",
            ApiKey = "private-key",
            BearerToken = "private-token",
            HttpClient = new HttpClient(handler),
            MaxRetries = 1,
        };
        using var client = new XTwitterScraperClient(options);
        HttpRequest<DraftCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = DraftCreateParams.FromRawUnchecked(
                Field("Cookie", "session=private-cookie"),
                Field("cursor", "private-query"),
                Field("text", "private-request-body")
            ),
        };
        var token = TestContext.Current.CancellationToken;
        var stdout = Console.Out;
        var stderr = Console.Error;
        using var output = new StringWriter();
        using var listener = new TextWriterTraceListener(output);
        Trace.Listeners.Add(listener);
        try
        {
            Console.SetOut(output);
            Console.SetError(output);
            using var response = await client.WithRawResponse.Execute(request, token);
            using var stream = await response.ReadAsStream(token);
            using var reader = new StreamReader(stream);
            Assert.Equal("private-response-body", reader.ReadToEnd());
            Assert.Equal(
                "session=private-reply",
                Assert.Single(response.GetHeaderValues("Set-Cookie"))
            );

            var error = await Assert.ThrowsAsync<XTwitterScraperBadRequestException>(() =>
                client.Drafts.Create(request.Params, token)
            );
            Assert.Equal("private-response-body", error.ResponseBody);
            Assert.Equal(3, handler.RequestCount);
            Assert.Empty(output.ToString());

            Trace.WriteLine(options);
            Trace.WriteLine(request);
            Trace.WriteLine(response);
            Trace.WriteLine(error);
            listener.Flush();
            var diagnostics = output.ToString();
            Assert.Contains(nameof(ClientOptions), diagnostics);
            Assert.Contains("POST", diagnostics);
            Assert.Contains("200", diagnostics);
            Assert.Contains("BadRequest", diagnostics);
            Assert.DoesNotContain("private-", diagnostics);
        }
        finally
        {
            Console.SetOut(stdout);
            Console.SetError(stderr);
            Trace.Listeners.Remove(listener);
        }
    }

    static Dictionary<string, JsonElement> Field(string name, string value) =>
        new() { [name] = JsonSerializer.SerializeToElement(value) };

    sealed class RetryHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Assert.Equal(
                "http://127.0.0.1/private-path/drafts?cursor=private-query",
                request.RequestUri?.AbsoluteUri
            );
            Assert.Equal("private-key", Assert.Single(request.Headers.GetValues("x-api-key")));
            Assert.Equal("Bearer private-token", request.Headers.Authorization?.ToString());
            Assert.Equal(
                "session=private-cookie",
                Assert.Single(request.Headers.GetValues("Cookie"))
            );
            Assert.NotNull(request.Content);
            var body = await request.Content.ReadAsStringAsync(
#if NET
                cancellationToken
#endif
            );
            Assert.Contains("private-request-body", body);

            var status = ++RequestCount switch
            {
                1 => HttpStatusCode.ServiceUnavailable,
                2 => HttpStatusCode.OK,
                _ => HttpStatusCode.BadRequest,
            };
            var response = new HttpResponseMessage(status)
            {
                Content = new StringContent("private-response-body"),
                ReasonPhrase = "private-reason",
            };
            response.Headers.Add("Set-Cookie", "session=private-reply");
            response.Headers.Add("Retry-After-Ms", "1");
            return response;
        }
    }
}

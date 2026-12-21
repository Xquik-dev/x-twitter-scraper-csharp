// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FsCheck.Xunit;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models.Drafts;
using XTwitterScraper.Models.Monitors;
using XTwitterScraper.Models.X.Dm;
using XTwitterScraper.Models.X.Lists;
using XTwitterScraper.Models.X.Sports;

namespace XTwitterScraper.Tests.Core;

public class PathParameterTest : TestBase
{
    static readonly char[] PathHostileAlphabet =
    [
        'a',
        '0',
        '-',
        '_',
        '~',
        '.',
        '/',
        '\\',
        '?',
        '#',
        '%',
        '2',
        'e',
        'E',
        'f',
        'F',
        ' ',
        '\t',
        '\r',
        '\n',
        '\0',
        '\x1f',
        '\x7f',
        ':',
        '@',
        'é',
    ];

    [Theory]
    [InlineData("1234567890", "1234567890")]
    [InlineData("name-1_v2.0~", "name-1_v2.0~")]
    [InlineData("a/b", "a%2Fb")]
    [InlineData(@"a\b", "a%5Cb")]
    [InlineData("a?b#c", "a%3Fb%23c")]
    [InlineData("a%2Fb", "a%252Fb")]
    [InlineData("café 1", "caf%C3%A9%201")]
    [InlineData("../account", "..%2Faccount")]
    [InlineData("../webhooks/wh_123", "..%2Fwebhooks%2Fwh_123")]
    [InlineData("../../account", "..%2F..%2Faccount")]
    [InlineData(@"..\webhooks\wh_123", "..%5Cwebhooks%5Cwh_123")]
    [InlineData("..%2Fwebhooks%2Fwh_123", "..%252Fwebhooks%252Fwh_123")]
    [InlineData("..%5Cwebhooks%5Cwh_123", "..%255Cwebhooks%255Cwh_123")]
    [InlineData("%2e", "%252e")]
    [InlineData("%2e%2e", "%252e%252e")]
    public async Task ListIdStaysBetweenTheRouteAndTheSuffix(string id, string segment)
    {
        using var response = await this.client.X.Lists.WithRawResponse.RetrieveTweets(
            id,
            new() { Cursor = "next" },
            TestContext.Current.CancellationToken
        );

        var uri = response.RawMessage.RequestMessage?.RequestUri;
        Assert.NotNull(uri);
        Assert.Equal($"/x/lists/{segment}/tweets?cursor=next", uri.PathAndQuery);
        Assert.Empty(uri.Fragment);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    [InlineData("\u00A0")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("\0")]
    [InlineData("id\0tail")]
    [InlineData("id\rtail")]
    [InlineData("id\ntail")]
    [InlineData("id\r\nX-Injected: 1")]
    [InlineData("id\ttail")]
    [InlineData("id\x1ftail")]
    [InlineData("id\x7ftail")]
    [InlineData("id\u0085tail")]
    public async Task MonitorIdMustNameAResource(string? id)
    {
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.Monitors.Retrieve(
                new MonitorRetrieveParams { ID = id },
                TestContext.Current.CancellationToken
            )
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    [InlineData("\u00A0")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("\0")]
    [InlineData("draft\0id")]
    [InlineData("draft\r\nX-Injected: 1")]
    [InlineData("draft\x1fid")]
    [InlineData("draft\x7fid")]
    [InlineData("draft\u0085id")]
    public async Task LowLevelExecuteRejectsInvalidIdsBeforeSending(string? id)
    {
        using var handler = new CountingLoopbackHandler();
        using XTwitterScraperClient isolatedClient = new()
        {
            BaseUrl = "http://127.0.0.1",
            ApiKey = "My API Key",
            HttpClient = new HttpClient(handler),
        };
        HttpRequest<DraftDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = new() { ID = id },
        };

        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            isolatedClient.WithRawResponse.Execute(request, TestContext.Current.CancellationToken)
        );

        Assert.Equal(0, handler.RequestCount);
    }

    [Theory]
    [InlineData("../account", "/drafts/..%2Faccount")]
    [InlineData("../webhooks/wh_123", "/drafts/..%2Fwebhooks%2Fwh_123")]
    [InlineData("../../account", "/drafts/..%2F..%2Faccount")]
    [InlineData(@"..\webhooks\wh_123", "/drafts/..%5Cwebhooks%5Cwh_123")]
    [InlineData("..%2Fwebhooks%2Fwh_123", "/drafts/..%252Fwebhooks%252Fwh_123")]
    [InlineData("draft_1?extra=1#frag", "/drafts/draft_1%3Fextra%3D1%23frag")]
    public async Task LowLevelExecuteEncodesSpecialCharactersInOneSegment(
        string id,
        string expectedPath
    )
    {
        HttpRequest<DraftDeleteParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = new() { ID = id },
        };

        using var response = await this.client.WithRawResponse.Execute(
            request,
            TestContext.Current.CancellationToken
        );

        var uri = response.RawMessage.RequestMessage?.RequestUri;
        Assert.NotNull(uri);
        Assert.Equal(expectedPath, uri.AbsolutePath);
        Assert.Empty(uri.Query);
        Assert.Empty(uri.Fragment);
    }

    [Fact]
    public async Task MultiSegmentRoutesRejectMissingAndInvalidFirstSegment()
    {
        Dictionary<string, JsonElement> empty = [];
        Dictionary<string, JsonElement> dmQuery = new()
        {
            ["account"] = JsonSerializer.SerializeToElement("example"),
        };

        DmDeleteMessageParams missingUser = new(empty, dmQuery) { MessageID = "m1" };
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.X.Dm.DeleteMessage(missingUser, TestContext.Current.CancellationToken)
        );

        SportRetrieveScoreboardParams missingLeague = new(empty, empty) { ID = "g1" };
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.X.Sports.RetrieveScoreboard(
                missingLeague,
                TestContext.Current.CancellationToken
            )
        );

        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.X.Dm.DeleteMessage(
                "m1",
                new() { UserID = "   ", Account = "example" },
                TestContext.Current.CancellationToken
            )
        );

        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.X.Dm.DeleteMessage(
                "m\nb",
                new() { UserID = "u1", Account = "example" },
                TestContext.Current.CancellationToken
            )
        );
    }

    [Fact]
    public void EachParameterKeepsItsOwnSegment()
    {
        ClientOptions options = new() { BaseUrl = "https://example.test/api/v1/" };
        using var optionsHttpClient = options.HttpClient;
        DmDeleteMessageParams parameters = new()
        {
            UserID = "u/1",
            MessageID = "m#2",
            Account = "example",
        };

        var uri = parameters.Url(options);

        Assert.Equal("/api/v1/x/dm/u%2F1/messages/m%232", uri.AbsolutePath);
        Assert.Equal("?account=example", uri.Query);
        Assert.Empty(uri.Fragment);
    }

    [Property(MaxTest = 250)]
    public void PathHostileCharactersStayInOneSegmentOrThrow(byte[]? indices)
    {
        if (indices is null)
        {
            AssertPathParameterInvariant(null);
            return;
        }

        var length = Math.Min(indices.Length, 16);
        var characters = new char[length];
        for (var index = 0; index < length; index++)
        {
            characters[index] = PathHostileAlphabet[indices[index] % PathHostileAlphabet.Length];
        }

        AssertPathParameterInvariant(new string(characters));
    }

    [Property(MaxTest = 250)]
    public void ArbitraryStringsStayInOneSegmentOrThrow(string? value)
    {
        if (value != null && value.Any(char.IsSurrogate))
        {
            return;
        }

        AssertPathParameterInvariant(value);
    }

    static void AssertPathParameterInvariant(string? value)
    {
        ClientOptions options = new() { BaseUrl = "https://example.test/api/v1" };
        using var optionsHttpClient = options.HttpClient;
        DraftDeleteParams draftParams = new() { ID = value };
        ListRetrieveTweetsParams listParams = new() { ID = value, Cursor = "next" };

        if (
            value is null
            || string.IsNullOrWhiteSpace(value)
            || value is "." or ".."
            || value.Any(char.IsControl)
        )
        {
            Assert.Throws<XTwitterScraperInvalidDataException>(() => draftParams.Url(options));
            Assert.Throws<XTwitterScraperInvalidDataException>(() => listParams.Url(options));
            return;
        }

        var encoded = Uri.EscapeDataString(value);
        var draftUri = draftParams.Url(options);
        Assert.Equal($"/api/v1/drafts/{encoded}", draftUri.AbsolutePath);
        Assert.Equal(5, draftUri.Segments.Length);
        Assert.Empty(draftUri.Query);
        Assert.Empty(draftUri.Fragment);

        var listUri = listParams.Url(options);
        Assert.Equal($"/api/v1/x/lists/{encoded}/tweets", listUri.AbsolutePath);
        Assert.Equal(7, listUri.Segments.Length);
        Assert.Equal("?cursor=next", listUri.Query);
        Assert.Empty(listUri.Fragment);
    }

    sealed class CountingLoopbackHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            cancellationToken.ThrowIfCancellationRequested();
            RequestCount++;
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json"),
                    RequestMessage = request,
                }
            );
        }
    }
}

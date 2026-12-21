// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models.X.Dm;

namespace XTwitterScraper.Tests.Core;

public class PathParameterTest : TestBase
{
    [Theory]
    [InlineData("1234567890", "1234567890")]
    [InlineData("name-1_v2.0~", "name-1_v2.0~")]
    [InlineData("a/b", "a%2Fb")]
    [InlineData(@"a\b", "a%5Cb")]
    [InlineData("a?b#c", "a%3Fb%23c")]
    [InlineData("a%2Fb", "a%252Fb")]
    [InlineData("café 1", "caf%C3%A9%201")]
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
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    public async Task MonitorIdMustNameAResource(string id)
    {
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.Monitors.Retrieve(id, new(), TestContext.Current.CancellationToken)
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
}

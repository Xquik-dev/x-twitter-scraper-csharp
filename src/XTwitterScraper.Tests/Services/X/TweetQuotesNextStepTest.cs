// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Models;

namespace XTwitterScraper.Tests.Services.X;

public class TweetQuotesNextStepTest
{
    const string Step = "Send the same request again with cursor set to next_cursor.";

    const string More =
        """{"has_next_page":true,"next_cursor":"DAACCgACGRElMJcAAA","next_step":"Send the same request again with cursor set to next_cursor.","tweets":[]}""";

    const string Last = """{"has_next_page":false,"next_cursor":"","tweets":[]}""";

    static async Task<PaginatedTweets> Quotes(string json)
    {
        using XTwitterScraperClient client = new()
        {
            BaseUrl = "http://127.0.0.1",
            ApiKey = "My API Key",
            HttpClient = new HttpClient(new PageHandler(json)),
            ResponseValidation = true,
        };

        var token = TestContext.Current.CancellationToken;
        return await client.X.Tweets.GetQuotes("1880000000000000000", null, token);
    }

    [Fact]
    public async Task GetQuotesReadsTheNextStepOfAPageWithMore()
    {
        var page = await Quotes(More);

        Assert.Equal(Step, page.NextStep);
    }

    [Fact]
    public async Task GetQuotesReadsNoNextStepOnALastPage()
    {
        var page = await Quotes(Last);

        Assert.Null(page.NextStep);
    }

    sealed class PageHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            if (
                request.RequestUri is not { Scheme: "http", Host: "127.0.0.1" }
                || !request.RequestUri.IsLoopback
            )
            {
                throw new InvalidOperationException(
                    "Tests may only request the literal loopback host."
                );
            }

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
                RequestMessage = request,
            };
            return Task.FromResult(response);
        }
    }
}

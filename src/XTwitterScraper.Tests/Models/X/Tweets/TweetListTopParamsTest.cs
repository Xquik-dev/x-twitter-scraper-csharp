// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Net.Http;
using XTwitterScraper.Models.X.Tweets;

namespace XTwitterScraper.Tests.Models.X.Tweets;

public class TweetListTopParamsTest : TestBase
{
    [Theory]
    [InlineData(null)]
    [InlineData(0L)]
    [InlineData(9000L)]
    public void PageBudgetIsSentOnlyAsAHeader(long? budget)
    {
        TweetListTopParams parameters = new() { PageSize = 5, PageBudgetMs = budget };
        using HttpRequestMessage request = new();

        parameters.AddHeadersToRequest(request, new() { ApiKey = "My API Key" });

        Assert.Equal(budget, parameters.PageBudgetMs);
        Assert.Equal(
            budget != null,
            request.Headers.TryGetValues("X-Xquik-Page-Budget-Ms", out var sent)
        );
        Assert.Equal(budget?.ToString(), sent == null ? null : string.Join(",", sent));
        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://xquik.com/api/v1/x/tweets/top?pageSize=5"),
                parameters.Url(new() { ApiKey = "My API Key" })
            )
        );
    }
}

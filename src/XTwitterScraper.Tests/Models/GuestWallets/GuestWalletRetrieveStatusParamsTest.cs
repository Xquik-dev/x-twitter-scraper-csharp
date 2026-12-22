// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http;
using XTwitterScraper.Models.GuestWallets;

namespace XTwitterScraper.Tests.Models.GuestWallets;

public class GuestWalletRetrieveStatusParamsTest : TestBase
{
    [Theory]
    [InlineData("My API Key", null)]
    [InlineData(null, "My Bearer Token")]
    [InlineData("My API Key", "My Bearer Token")]
    public void EitherCredentialIsSent(string? apiKey, string? bearerToken)
    {
        using HttpRequestMessage request = new();
        GuestWalletRetrieveStatusParams parameters = new();

        parameters.AddHeadersToRequest(
            request,
            new() { ApiKey = apiKey, BearerToken = bearerToken }
        );

        Assert.Equal(apiKey != null, request.Headers.Contains("x-api-key"));
        Assert.Equal(bearerToken, request.Headers.Authorization?.Parameter);
        Assert.Equal(bearerToken == null ? null : "Bearer", request.Headers.Authorization?.Scheme);
    }
}

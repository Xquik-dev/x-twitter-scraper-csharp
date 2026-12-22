// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Net.Http;
using System.Text.Json;
using XTwitterScraper.Models.GuestWallets;

namespace XTwitterScraper.Tests.Models.GuestWallets;

public class GuestWalletTopupParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GuestWalletTopupParams
        {
            AmountMinor = 1000,
            IdempotencyKey = "e1cb97D8-dDF3-4AaA-ad0a-49E4A0d1CfAa",
        };

        long expectedAmountMinor = 1000;
        JsonElement expectedCurrency = JsonSerializer.SerializeToElement("usd");
        string expectedIdempotencyKey = "e1cb97D8-dDF3-4AaA-ad0a-49E4A0d1CfAa";

        Assert.Equal(expectedAmountMinor, parameters.AmountMinor);
        Assert.True(JsonElement.DeepEquals(expectedCurrency, parameters.Currency));
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
    }

    [Fact]
    public void Url_Works()
    {
        GuestWalletTopupParams parameters = new()
        {
            AmountMinor = 1000,
            Currency = JsonSerializer.SerializeToElement("usd"),
            IdempotencyKey = "e1cb97D8-dDF3-4AaA-ad0a-49E4A0d1CfAa",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key", BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://xquik.com/api/v1/guest-wallets/topups"), url)
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        GuestWalletTopupParams parameters = new()
        {
            AmountMinor = 1000,
            Currency = JsonSerializer.SerializeToElement("usd"),
            IdempotencyKey = "e1cb97D8-dDF3-4AaA-ad0a-49E4A0d1CfAa",
        };

        parameters.AddHeadersToRequest(
            requestMessage,
            new() { ApiKey = "My API Key", BearerToken = "My Bearer Token" }
        );

        Assert.Equal(
            ["e1cb97D8-dDF3-4AaA-ad0a-49E4A0d1CfAa"],
            requestMessage.Headers.GetValues("Idempotency-Key")
        );
    }

    [Theory]
    [InlineData("My API Key", null)]
    [InlineData(null, "My Bearer Token")]
    [InlineData("My API Key", "My Bearer Token")]
    public void EitherCredentialIsSent(string? apiKey, string? bearerToken)
    {
        using HttpRequestMessage request = new();
        GuestWalletTopupParams parameters = new()
        {
            AmountMinor = 1000,
            IdempotencyKey = "topup-1",
        };

        parameters.AddHeadersToRequest(
            request,
            new() { ApiKey = apiKey, BearerToken = bearerToken }
        );

        Assert.Equal(apiKey != null, request.Headers.Contains("x-api-key"));
        Assert.Equal(bearerToken, request.Headers.Authorization?.Parameter);
        Assert.Equal(bearerToken == null ? null : "Bearer", request.Headers.Authorization?.Scheme);
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GuestWalletTopupParams
        {
            AmountMinor = 1000,
            IdempotencyKey = "e1cb97D8-dDF3-4AaA-ad0a-49E4A0d1CfAa",
        };

        GuestWalletTopupParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

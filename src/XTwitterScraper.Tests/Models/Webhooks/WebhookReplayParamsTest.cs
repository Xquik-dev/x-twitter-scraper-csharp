// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Text.Json;
using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models;
using XTwitterScraper.Models.Webhooks;

namespace XTwitterScraper.Tests.Models.Webhooks;

public class WebhookReplayParamsTest : TestBase
{
    static WebhookReplayParams Window() =>
        new()
        {
            ID = "42",
            From = DateTimeOffset.Parse("2026-12-10T09:00:00Z"),
            To = DateTimeOffset.Parse("2026-12-10T12:00:00+02:00"),
            Status = WebhookReplayStatus.Exhausted,
        };

    static async Task<JsonElement> Body(WebhookReplayParams parameters)
    {
        using var content = parameters.BodyContent()!;
        Assert.Equal("application/json", content.Headers.ContentType?.MediaType);
        return JsonSerializer.Deserialize<JsonElement>(
            await content.ReadAsStringAsync(
#if NET
                TestContext.Current.CancellationToken
#endif
            )
        );
    }

    [Fact]
    public async Task BodyHoldsTheWindowStatusAndEventTypes()
    {
        var parameters = Window() with
        {
            EventTypes = [EventType.TweetNew, PostEventType.PostReplyNew],
        };

        var body = await Body(parameters);

        Assert.True(
            JsonElement.DeepEquals(
                JsonSerializer.Deserialize<JsonElement>(
                    """
                    {
                      "from": "2026-12-10T09:00:00+00:00",
                      "to": "2026-12-10T12:00:00+02:00",
                      "status": "exhausted",
                      "eventTypes": ["tweet.new", "post.reply.new"]
                    }
                    """
                ),
                body
            ),
            body.GetRawText()
        );
    }

    [Fact]
    public async Task BodyLeavesOutUnsetEventTypes()
    {
        var parameters = Window() with { EventTypes = null };

        Assert.Null(parameters.EventTypes);
        Assert.False((await Body(parameters)).TryGetProperty("eventTypes", out _));
    }

    [Fact]
    public void Url_Works()
    {
        var url = Window().Url(new() { ApiKey = "My API Key", BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://xquik.com/api/v1/webhooks/42/replay"), url)
        );
    }

    [Theory]
    [InlineData(WebhookReplayStatus.Exhausted, "exhausted")]
    [InlineData(WebhookReplayStatus.Delivered, "delivered")]
    [InlineData(WebhookReplayStatus.All, "all")]
    public void EachStatusReadsAndWritesItsValue(WebhookReplayStatus status, string wire)
    {
        ApiEnum<string, WebhookReplayStatus> value = status;
        ApiEnum<string, WebhookReplayStatus> read = wire;

        value.Validate();
        Assert.Equal(wire, value.Raw());
        Assert.Equal(status, read.Value());
    }

    [Fact]
    public void UnknownStatusFailsValidation()
    {
        ApiEnum<string, WebhookReplayStatus> value = "pending";

        Assert.Throws<XTwitterScraperInvalidDataException>(() => value.Validate());
    }
}

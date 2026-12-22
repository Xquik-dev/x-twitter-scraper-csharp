// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models;
using XTwitterScraper.Models.Webhooks;

namespace XTwitterScraper.Tests.Services;

public class WebhookServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var webhook = await this.client.Webhooks.Create(
            new()
            {
                EventTypes = [EventType.TweetNew, EventType.TweetReply],
                UrlValue = "https://example.com/webhook",
            },
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(webhook);
    }

    [Fact]
    public async Task Update_Works()
    {
        var webhook = await this.client.Webhooks.Update(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(webhook);
    }

    [Fact]
    public async Task List_Works()
    {
        var webhooks = await this.client.Webhooks.List(
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(webhooks);
    }

    [Fact]
    public async Task Deactivate_Works()
    {
        var response = await this.client.Webhooks.Deactivate(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task ListDeliveries_Works()
    {
        var response = await this.client.Webhooks.ListDeliveries(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task Replay_Works()
    {
        var response = await this.client.Webhooks.Replay(
            "id",
            new()
            {
                From = DateTimeOffset.Parse("2026-12-10T09:00:00Z"),
                To = DateTimeOffset.Parse("2026-12-10T10:00:00Z"),
                Status = WebhookReplayStatus.Exhausted,
            },
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task Replay_NeedsAnID()
    {
        await Assert.ThrowsAsync<XTwitterScraperInvalidDataException>(() =>
            this.client.Webhooks.Replay(
                new()
                {
                    From = DateTimeOffset.Parse("2026-12-10T09:00:00Z"),
                    To = DateTimeOffset.Parse("2026-12-10T10:00:00Z"),
                    Status = WebhookReplayStatus.All,
                },
                TestContext.Current.CancellationToken
            )
        );
    }

    [Fact]
    public async Task Replay_WithRawResponse_Works()
    {
        using var response = await this.client.Webhooks.WithRawResponse.Replay(
            "id",
            new()
            {
                From = DateTimeOffset.Parse("2026-12-10T09:00:00Z"),
                To = DateTimeOffset.Parse("2026-12-10T10:00:00Z"),
                Status = WebhookReplayStatus.Delivered,
            },
            TestContext.Current.CancellationToken
        );
        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Resume_Works()
    {
        var response = await this.client.Webhooks.Resume(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task Test_Works()
    {
        var response = await this.client.Webhooks.Test(
            "id",
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(response);
    }

    [Fact]
    public async Task CreateTelegramLink_Works()
    {
        var result = await this.client.Webhooks.CreateTelegramLink(
            new(),
            TestContext.Current.CancellationToken
        );
        Assert.NotNull(result);
    }
}

// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models.Webhooks;

namespace XTwitterScraper.Tests.Models.Webhooks;

public class WebhookReplayResponseTest : TestBase
{
    [Fact]
    public void ReadsTheQueuedCount()
    {
        var response = JsonSerializer.Deserialize<WebhookReplayResponse>(
            """{"queued":3}""",
            ModelBase.SerializerOptions
        );

        Assert.NotNull(response);
        response.Validate();
        Assert.Equal(3, response.Queued);
        Assert.Equal(new WebhookReplayResponse { Queued = 3 }, response);
    }

    [Fact]
    public void MissingCountFailsValidation()
    {
        var response = JsonSerializer.Deserialize<WebhookReplayResponse>(
            "{}",
            ModelBase.SerializerOptions
        );

        Assert.NotNull(response);
        Assert.Throws<XTwitterScraperInvalidDataException>(() => response.Validate());
    }
}

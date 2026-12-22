// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Models.Webhooks;

/// <summary>
/// Which deliveries a replay covers.
/// </summary>
[JsonConverter(typeof(WebhookReplayStatusConverter))]
public enum WebhookReplayStatus
{
    /// <summary>
    /// Deliveries that ended without success.
    /// </summary>
    Exhausted,

    /// <summary>
    /// Accepted deliveries.
    /// </summary>
    Delivered,

    /// <summary>
    /// Both exhausted and accepted deliveries.
    /// </summary>
    All,
}

sealed class WebhookReplayStatusConverter : JsonConverter<WebhookReplayStatus>
{
    public override WebhookReplayStatus Read(
        ref Utf8JsonReader reader,
        global::System.Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "exhausted" => WebhookReplayStatus.Exhausted,
            "delivered" => WebhookReplayStatus.Delivered,
            "all" => WebhookReplayStatus.All,
            _ => (WebhookReplayStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        WebhookReplayStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                WebhookReplayStatus.Exhausted => "exhausted",
                WebhookReplayStatus.Delivered => "delivered",
                WebhookReplayStatus.All => "all",
                _ => throw new XTwitterScraperInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

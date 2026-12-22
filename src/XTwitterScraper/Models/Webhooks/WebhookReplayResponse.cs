// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;

namespace XTwitterScraper.Models.Webhooks;

[JsonConverter(typeof(JsonModelConverter<WebhookReplayResponse, WebhookReplayResponseFromRaw>))]
public sealed record class WebhookReplayResponse : JsonModel
{
    /// <summary>
    /// Number of deliveries queued for replay.
    /// </summary>
    public required long Queued
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("queued");
        }
        init { this._rawData.Set("queued", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Queued;
    }

    public WebhookReplayResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookReplayResponse(WebhookReplayResponse webhookReplayResponse)
        : base(webhookReplayResponse) { }
#pragma warning restore CS8618

    public WebhookReplayResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookReplayResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WebhookReplayResponseFromRaw.FromRawUnchecked"/>
    public static WebhookReplayResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WebhookReplayResponseFromRaw : IFromRawJson<WebhookReplayResponse>
{
    /// <inheritdoc/>
    public WebhookReplayResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => WebhookReplayResponse.FromRawUnchecked(rawData);
}

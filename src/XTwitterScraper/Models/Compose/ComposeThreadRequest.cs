// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Models.Compose;

/// <summary>
/// Turn a topic into a sequence of connected posts.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeThreadRequest, ComposeThreadRequestFromRaw>))]
public sealed record class ComposeThreadRequest : JsonModel
{
    public JsonElement Step
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("step");
        }
        init { this._rawData.Set("step", value); }
    }

    /// <summary>
    /// Subject and facts for an ordered thread.
    /// </summary>
    public required string Topic
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("topic");
        }
        init { this._rawData.Set("topic", value); }
    }

    /// <summary>
    /// Facts or a language note such as "Write in Spanish". Defaults to the language of the topic.
    /// </summary>
    public string? AdditionalContext
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("additionalContext");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("additionalContext", value);
        }
    }

    /// <summary>
    /// Username whose saved style applies to the whole thread.
    /// </summary>
    public string? StyleUsername
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("styleUsername");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("styleUsername", value);
        }
    }

    /// <summary>
    /// Tone to keep across the posts.
    /// </summary>
    public string? Tone
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tone");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("tone", value);
        }
    }

    /// <summary>
    /// Number of posts in the thread, from 2 to 7. Defaults to 3.
    /// </summary>
    public long? Count
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("count");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("count", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Step, JsonSerializer.SerializeToElement("thread")))
        {
            throw new XTwitterScraperInvalidDataException("Invalid value given for constant");
        }
        _ = this.Topic;
        _ = this.AdditionalContext;
        _ = this.StyleUsername;
        _ = this.Tone;
        _ = this.Count;
    }

    public ComposeThreadRequest()
    {
        this.Step = JsonSerializer.SerializeToElement("thread");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeThreadRequest(ComposeThreadRequest composeThreadRequest)
        : base(composeThreadRequest) { }
#pragma warning restore CS8618

    public ComposeThreadRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Step = JsonSerializer.SerializeToElement("thread");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeThreadRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeThreadRequestFromRaw.FromRawUnchecked"/>
    public static ComposeThreadRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeThreadRequestFromRaw : IFromRawJson<ComposeThreadRequest>
{
    /// <inheritdoc/>
    public ComposeThreadRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeThreadRequest.FromRawUnchecked(rawData);
}

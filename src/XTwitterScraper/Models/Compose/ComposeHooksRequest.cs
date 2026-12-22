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
/// Write several opening lines for the same topic.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeHooksRequest, ComposeHooksRequestFromRaw>))]
public sealed record class ComposeHooksRequest : JsonModel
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
    /// Topic, trend or post for distinct openings.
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
    /// Angles or a language note such as "Write in Spanish". Defaults to the language of the topic.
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
    /// Username whose saved style guides each opening.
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
    /// Tone for the opening lines.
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
    /// Number of distinct openings, from 3 to 5. Defaults to 3.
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
        if (!JsonElement.DeepEquals(this.Step, JsonSerializer.SerializeToElement("hooks")))
        {
            throw new XTwitterScraperInvalidDataException("Invalid value given for constant");
        }
        _ = this.Topic;
        _ = this.AdditionalContext;
        _ = this.StyleUsername;
        _ = this.Tone;
        _ = this.Count;
    }

    public ComposeHooksRequest()
    {
        this.Step = JsonSerializer.SerializeToElement("hooks");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeHooksRequest(ComposeHooksRequest composeHooksRequest)
        : base(composeHooksRequest) { }
#pragma warning restore CS8618

    public ComposeHooksRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Step = JsonSerializer.SerializeToElement("hooks");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeHooksRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeHooksRequestFromRaw.FromRawUnchecked"/>
    public static ComposeHooksRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeHooksRequestFromRaw : IFromRawJson<ComposeHooksRequest>
{
    /// <inheritdoc/>
    public ComposeHooksRequest FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ComposeHooksRequest.FromRawUnchecked(rawData);
}

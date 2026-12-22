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
/// Rewrite a draft and compare its scores before and after.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeHumanizeRequest, ComposeHumanizeRequestFromRaw>))]
public sealed record class ComposeHumanizeRequest : JsonModel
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
    /// Draft to rewrite without changing its facts.
    /// </summary>
    public required string Draft
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("draft");
        }
        init { this._rawData.Set("draft", value); }
    }

    /// <summary>
    /// Details to keep or a language note such as "Write in Spanish". Defaults to the language of the draft.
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
    /// Username whose saved style guides the rewrite.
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
    /// Tone for the revised draft.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Step, JsonSerializer.SerializeToElement("humanize")))
        {
            throw new XTwitterScraperInvalidDataException("Invalid value given for constant");
        }
        _ = this.Draft;
        _ = this.AdditionalContext;
        _ = this.StyleUsername;
        _ = this.Tone;
    }

    public ComposeHumanizeRequest()
    {
        this.Step = JsonSerializer.SerializeToElement("humanize");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeHumanizeRequest(ComposeHumanizeRequest composeHumanizeRequest)
        : base(composeHumanizeRequest) { }
#pragma warning restore CS8618

    public ComposeHumanizeRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Step = JsonSerializer.SerializeToElement("humanize");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeHumanizeRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeHumanizeRequestFromRaw.FromRawUnchecked"/>
    public static ComposeHumanizeRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeHumanizeRequestFromRaw : IFromRawJson<ComposeHumanizeRequest>
{
    /// <inheritdoc/>
    public ComposeHumanizeRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeHumanizeRequest.FromRawUnchecked(rawData);
}

// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;

namespace XTwitterScraper.Models.Compose;

/// <summary>
/// Draft a reply or quote from the text of a post.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ComposeTargetTextRequest, ComposeTargetTextRequestFromRaw>)
)]
public sealed record class ComposeTargetTextRequest : JsonModel
{
    /// <summary>
    /// Whether to reply to the post or quote it.
    /// </summary>
    public required ApiEnum<string, ComposeTargetStep> Step
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ComposeTargetStep>>("step");
        }
        init { this._rawData.Set("step", value); }
    }

    /// <summary>
    /// Text of the post to answer or quote.
    /// </summary>
    public required string TargetText
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("targetText");
        }
        init { this._rawData.Set("targetText", value); }
    }

    /// <summary>
    /// Facts, context or a language note such as "Write in Spanish". Defaults to the language of the post.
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
    /// Username whose saved style guides the draft.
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
    /// How the reply or quote should sound.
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
        this.Step.Validate();
        _ = this.TargetText;
        _ = this.AdditionalContext;
        _ = this.StyleUsername;
        _ = this.Tone;
    }

    public ComposeTargetTextRequest() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeTargetTextRequest(ComposeTargetTextRequest composeTargetTextRequest)
        : base(composeTargetTextRequest) { }
#pragma warning restore CS8618

    public ComposeTargetTextRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeTargetTextRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeTargetTextRequestFromRaw.FromRawUnchecked"/>
    public static ComposeTargetTextRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeTargetTextRequestFromRaw : IFromRawJson<ComposeTargetTextRequest>
{
    /// <inheritdoc/>
    public ComposeTargetTextRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeTargetTextRequest.FromRawUnchecked(rawData);
}

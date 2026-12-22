// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;

namespace XTwitterScraper.Models.Compose;

/// <summary>
/// Drafts and credit cost for a reply, quote, humanize, thread or hooks step.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeWritingResult, ComposeWritingResultFromRaw>))]
public sealed record class ComposeWritingResult : JsonModel
{
    /// <summary>
    /// The step that ran.
    /// </summary>
    public required ApiEnum<string, ComposeWritingStep> Step
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ComposeWritingStep>>("step");
        }
        init { this._rawData.Set("step", value); }
    }

    /// <summary>
    /// Whether the step returned drafts.
    /// </summary>
    public required bool Generated
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("generated");
        }
        init { this._rawData.Set("generated", value); }
    }

    /// <summary>
    /// Credits this request cost. 0 when no draft passed.
    /// </summary>
    public required long CreditsCharged
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("creditsCharged");
        }
        init { this._rawData.Set("creditsCharged", value); }
    }

    /// <summary>
    /// Verified posts in reading order. An empty list costs nothing.
    /// </summary>
    public required IReadOnlyList<ComposeVerifiedDraft> Drafts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ComposeVerifiedDraft>>("drafts");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ComposeVerifiedDraft>>(
                "drafts",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Scores before the rewrite, for the humanize step.
    /// </summary>
    public ComposeOriginalScores? Before
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ComposeOriginalScores>("before");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("before", value);
        }
    }

    /// <summary>
    /// Why the step returned no drafts.
    /// </summary>
    public ApiEnum<string, ComposeFallbackReason>? FallbackReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ComposeFallbackReason>>(
                "fallbackReason"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("fallbackReason", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Step.Validate();
        _ = this.Generated;
        _ = this.CreditsCharged;
        foreach (var item in this.Drafts)
        {
            item.Validate();
        }
        this.Before?.Validate();
        this.FallbackReason?.Validate();
    }

    public ComposeWritingResult() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeWritingResult(ComposeWritingResult composeWritingResult)
        : base(composeWritingResult) { }
#pragma warning restore CS8618

    public ComposeWritingResult(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeWritingResult(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeWritingResultFromRaw.FromRawUnchecked"/>
    public static ComposeWritingResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeWritingResultFromRaw : IFromRawJson<ComposeWritingResult>
{
    /// <inheritdoc/>
    public ComposeWritingResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeWritingResult.FromRawUnchecked(rawData);
}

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
/// Verified drafts for a compose, generate or refine step. When no draft passes, the raw data can also hold the free guidance for the step.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeGenerationResult, ComposeGenerationResultFromRaw>))]
public sealed record class ComposeGenerationResult : JsonModel
{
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
    /// Drafts that passed every check. An empty list costs nothing.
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
    /// What to do next.
    /// </summary>
    public required string NextStep
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("nextStep");
        }
        init { this._rawData.Set("nextStep", value); }
    }

    /// <summary>
    /// Why the step returned no drafts.
    /// </summary>
    public string? FallbackReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("fallbackReason");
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
        _ = this.Generated;
        _ = this.CreditsCharged;
        foreach (var item in this.Drafts)
        {
            item.Validate();
        }
        _ = this.NextStep;
        _ = this.FallbackReason;
    }

    public ComposeGenerationResult() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeGenerationResult(ComposeGenerationResult composeGenerationResult)
        : base(composeGenerationResult) { }
#pragma warning restore CS8618

    public ComposeGenerationResult(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeGenerationResult(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeGenerationResultFromRaw.FromRawUnchecked"/>
    public static ComposeGenerationResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeGenerationResultFromRaw : IFromRawJson<ComposeGenerationResult>
{
    /// <inheritdoc/>
    public ComposeGenerationResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeGenerationResult.FromRawUnchecked(rawData);
}

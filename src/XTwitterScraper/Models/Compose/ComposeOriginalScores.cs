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
/// Scores of a draft before its rewrite.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeOriginalScores, ComposeOriginalScoresFromRaw>))]
public sealed record class ComposeOriginalScores : JsonModel
{
    /// <summary>
    /// Combined detector score out of 100.
    /// </summary>
    public required double HumanScore
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("humanScore");
        }
        init { this._rawData.Set("humanScore", value); }
    }

    /// <summary>
    /// The score each detector gave.
    /// </summary>
    public required ComposeDetectorScores DetectorScores
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ComposeDetectorScores>("detectorScores");
        }
        init { this._rawData.Set("detectorScores", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.HumanScore;
        this.DetectorScores.Validate();
    }

    public ComposeOriginalScores() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeOriginalScores(ComposeOriginalScores composeOriginalScores)
        : base(composeOriginalScores) { }
#pragma warning restore CS8618

    public ComposeOriginalScores(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeOriginalScores(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeOriginalScoresFromRaw.FromRawUnchecked"/>
    public static ComposeOriginalScores FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeOriginalScoresFromRaw : IFromRawJson<ComposeOriginalScores>
{
    /// <inheritdoc/>
    public ComposeOriginalScores FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeOriginalScores.FromRawUnchecked(rawData);
}

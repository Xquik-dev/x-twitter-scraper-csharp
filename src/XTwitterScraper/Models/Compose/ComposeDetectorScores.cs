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
/// The score each detector gave, out of 100.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeDetectorScores, ComposeDetectorScoresFromRaw>))]
public sealed record class ComposeDetectorScores : JsonModel
{
    public required double Deberta
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("deberta");
        }
        init { this._rawData.Set("deberta", value); }
    }

    public required double Modernbert
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("modernbert");
        }
        init { this._rawData.Set("modernbert", value); }
    }

    public required double Roberta
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("roberta");
        }
        init { this._rawData.Set("roberta", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Deberta;
        _ = this.Modernbert;
        _ = this.Roberta;
    }

    public ComposeDetectorScores() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeDetectorScores(ComposeDetectorScores composeDetectorScores)
        : base(composeDetectorScores) { }
#pragma warning restore CS8618

    public ComposeDetectorScores(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeDetectorScores(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeDetectorScoresFromRaw.FromRawUnchecked"/>
    public static ComposeDetectorScores FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeDetectorScoresFromRaw : IFromRawJson<ComposeDetectorScores>
{
    /// <inheritdoc/>
    public ComposeDetectorScores FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeDetectorScores.FromRawUnchecked(rawData);
}

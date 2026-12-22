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
/// The voice check result of a draft.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeVoiceGate, ComposeVoiceGateFromRaw>))]
public sealed record class ComposeVoiceGate : JsonModel
{
    /// <summary>
    /// Whether the draft passed. Always true for a returned draft.
    /// </summary>
    public required bool Passed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("passed");
        }
        init { this._rawData.Set("passed", value); }
    }

    /// <summary>
    /// Voice check score.
    /// </summary>
    public required double Score
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("score");
        }
        init { this._rawData.Set("score", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Passed;
        _ = this.Score;
    }

    public ComposeVoiceGate() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeVoiceGate(ComposeVoiceGate composeVoiceGate)
        : base(composeVoiceGate) { }
#pragma warning restore CS8618

    public ComposeVoiceGate(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeVoiceGate(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeVoiceGateFromRaw.FromRawUnchecked"/>
    public static ComposeVoiceGate FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeVoiceGateFromRaw : IFromRawJson<ComposeVoiceGate>
{
    /// <inheritdoc/>
    public ComposeVoiceGate FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ComposeVoiceGate.FromRawUnchecked(rawData);
}

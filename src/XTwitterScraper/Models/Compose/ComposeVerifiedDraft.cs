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
/// A draft that passed the voice check and all 3 detectors.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeVerifiedDraft, ComposeVerifiedDraftFromRaw>))]
public sealed record class ComposeVerifiedDraft : JsonModel
{
    /// <summary>
    /// Text of the post.
    /// </summary>
    public required string Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <summary>
    /// Combined detector score, from 55 to 100.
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

    /// <summary>
    /// The voice check result.
    /// </summary>
    public required ComposeVoiceGate VoiceGate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ComposeVoiceGate>("voiceGate");
        }
        init { this._rawData.Set("voiceGate", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Text;
        _ = this.HumanScore;
        this.DetectorScores.Validate();
        this.VoiceGate.Validate();
    }

    public ComposeVerifiedDraft() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeVerifiedDraft(ComposeVerifiedDraft composeVerifiedDraft)
        : base(composeVerifiedDraft) { }
#pragma warning restore CS8618

    public ComposeVerifiedDraft(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeVerifiedDraft(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeVerifiedDraftFromRaw.FromRawUnchecked"/>
    public static ComposeVerifiedDraft FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeVerifiedDraftFromRaw : IFromRawJson<ComposeVerifiedDraft>
{
    /// <inheritdoc/>
    public ComposeVerifiedDraft FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeVerifiedDraft.FromRawUnchecked(rawData);
}

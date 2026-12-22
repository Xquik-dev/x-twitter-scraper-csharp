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
/// Reply to or quote a post from your gallery or monitor events.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeTargetIdRequest, ComposeTargetIdRequestFromRaw>))]
public sealed record class ComposeTargetIdRequest : JsonModel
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
    /// ID of a post in your gallery or monitor events. For other posts, send the text with <see cref="ComposeTargetTextRequest"/>.
    /// </summary>
    public required string TweetID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("tweetId");
        }
        init { this._rawData.Set("tweetId", value); }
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
        _ = this.TweetID;
        _ = this.AdditionalContext;
        _ = this.StyleUsername;
        _ = this.Tone;
    }

    public ComposeTargetIdRequest() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeTargetIdRequest(ComposeTargetIdRequest composeTargetIdRequest)
        : base(composeTargetIdRequest) { }
#pragma warning restore CS8618

    public ComposeTargetIdRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeTargetIdRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeTargetIdRequestFromRaw.FromRawUnchecked"/>
    public static ComposeTargetIdRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeTargetIdRequestFromRaw : IFromRawJson<ComposeTargetIdRequest>
{
    /// <inheritdoc/>
    public ComposeTargetIdRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeTargetIdRequest.FromRawUnchecked(rawData);
}

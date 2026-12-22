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
/// Generate drafts from a topic.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ComposeGenerateRequest, ComposeGenerateRequestFromRaw>))]
public sealed record class ComposeGenerateRequest : JsonModel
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
    /// Subject for the post.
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
    /// Maximum number of drafts to return, from 1 to 8. Defaults to 4. Drafts that fail a check are left out.
    /// </summary>
    public long? CandidateCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("candidateCount");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("candidateCount", value);
        }
    }

    /// <summary>
    /// Goal for the drafts. Defaults to engagement.
    /// </summary>
    public ApiEnum<string, Goal>? Goal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Goal>>("goal");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("goal", value);
        }
    }

    /// <summary>
    /// Username from a style analysis saved to this account.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Step, JsonSerializer.SerializeToElement("generate")))
        {
            throw new XTwitterScraperInvalidDataException("Invalid value given for constant");
        }
        _ = this.Topic;
        _ = this.CandidateCount;
        this.Goal?.Validate();
        _ = this.StyleUsername;
    }

    public ComposeGenerateRequest()
    {
        this.Step = JsonSerializer.SerializeToElement("generate");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComposeGenerateRequest(ComposeGenerateRequest composeGenerateRequest)
        : base(composeGenerateRequest) { }
#pragma warning restore CS8618

    public ComposeGenerateRequest(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Step = JsonSerializer.SerializeToElement("generate");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComposeGenerateRequest(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ComposeGenerateRequestFromRaw.FromRawUnchecked"/>
    public static ComposeGenerateRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ComposeGenerateRequestFromRaw : IFromRawJson<ComposeGenerateRequest>
{
    /// <inheritdoc/>
    public ComposeGenerateRequest FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ComposeGenerateRequest.FromRawUnchecked(rawData);
}

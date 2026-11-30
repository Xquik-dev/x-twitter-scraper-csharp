// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;

namespace XTwitterScraper.Models;

/// <summary>
/// Company logo image attached to a work experience entry.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        UserWorkExperienceCompanyImage,
        UserWorkExperienceCompanyImageFromRaw
    >)
)]
public sealed record class UserWorkExperienceCompanyImage : JsonModel
{
    /// <summary>
    /// X media ID of the company image.
    /// </summary>
    public string? MediaID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("mediaId");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("mediaId", value);
        }
    }

    /// <summary>
    /// Full-size company image URL.
    /// </summary>
    public string? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("url");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.MediaID;
        _ = this.Url;
    }

    public UserWorkExperienceCompanyImage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserWorkExperienceCompanyImage(
        UserWorkExperienceCompanyImage userWorkExperienceCompanyImage
    )
        : base(userWorkExperienceCompanyImage) { }
#pragma warning restore CS8618

    public UserWorkExperienceCompanyImage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UserWorkExperienceCompanyImage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UserWorkExperienceCompanyImageFromRaw.FromRawUnchecked"/>
    public static UserWorkExperienceCompanyImage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UserWorkExperienceCompanyImageFromRaw : IFromRawJson<UserWorkExperienceCompanyImage>
{
    /// <inheritdoc/>
    public UserWorkExperienceCompanyImage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UserWorkExperienceCompanyImage.FromRawUnchecked(rawData);
}

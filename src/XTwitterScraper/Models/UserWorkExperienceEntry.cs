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
/// Public work experience entry shown on an X profile.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UserWorkExperienceEntry, UserWorkExperienceEntryFromRaw>))]
public sealed record class UserWorkExperienceEntry : JsonModel
{
    /// <summary>
    /// Entry ID assigned by X.
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    /// <summary>
    /// Job title or role.
    /// </summary>
    public string? Title
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("title");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("title", value);
        }
    }

    /// <summary>
    /// Employer or organization name.
    /// </summary>
    public string? CompanyName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("companyName");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("companyName", value);
        }
    }

    /// <summary>
    /// Employment type reported by X.
    /// </summary>
    public string? EmploymentType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("employmentType");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("employmentType", value);
        }
    }

    /// <summary>
    /// Job location text.
    /// </summary>
    public string? Location
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("location");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("location", value);
        }
    }

    /// <summary>
    /// Role summary text.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// Start month from 1 to 12.
    /// </summary>
    public long? StartMonth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("startMonth");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("startMonth", value);
        }
    }

    /// <summary>
    /// Start year.
    /// </summary>
    public long? StartYear
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("startYear");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("startYear", value);
        }
    }

    /// <summary>
    /// End month from 1 to 12. Omitted for current roles.
    /// </summary>
    public long? EndMonth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("endMonth");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("endMonth", value);
        }
    }

    /// <summary>
    /// End year. Omitted for current roles.
    /// </summary>
    public long? EndYear
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("endYear");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("endYear", value);
        }
    }

    /// <summary>
    /// Company logo image attached to a work experience entry.
    /// </summary>
    public UserWorkExperienceCompanyImage? CompanyImage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UserWorkExperienceCompanyImage>("companyImage");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("companyImage", value);
        }
    }

    /// <summary>
    /// X account linked to a work experience entry.
    /// </summary>
    public UserWorkExperienceCompanyUser? CompanyUser
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UserWorkExperienceCompanyUser>("companyUser");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("companyUser", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Title;
        _ = this.CompanyName;
        _ = this.EmploymentType;
        _ = this.Location;
        _ = this.Description;
        _ = this.StartMonth;
        _ = this.StartYear;
        _ = this.EndMonth;
        _ = this.EndYear;
        this.CompanyImage?.Validate();
        this.CompanyUser?.Validate();
    }

    public UserWorkExperienceEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserWorkExperienceEntry(UserWorkExperienceEntry userWorkExperienceEntry)
        : base(userWorkExperienceEntry) { }
#pragma warning restore CS8618

    public UserWorkExperienceEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UserWorkExperienceEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UserWorkExperienceEntryFromRaw.FromRawUnchecked"/>
    public static UserWorkExperienceEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UserWorkExperienceEntryFromRaw : IFromRawJson<UserWorkExperienceEntry>
{
    /// <inheritdoc/>
    public UserWorkExperienceEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UserWorkExperienceEntry.FromRawUnchecked(rawData);
}

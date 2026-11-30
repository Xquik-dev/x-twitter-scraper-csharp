// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Text.Json;
using XTwitterScraper.Core;
using XTwitterScraper.Models;
using XTwitterScraper.Models.X.Communities;
using XTwitterScraper.Models.X.Tweets;

namespace XTwitterScraper.Tests.Models;

public class WorkExperienceTest
{
    const string Profile =
        "\"id\":\"1\",\"name\":\"Someone\",\"username\":\"someone\",\"verified\":true";

    const string PastRole =
        "{\"id\":\"1453\",\"title\":\"Staff Engineer\",\"companyName\":\"Example Org\","
        + "\"employmentType\":\"FullTime\",\"location\":\"Toronto\","
        + "\"description\":\"Led the search team.\",\"startMonth\":3,\"startYear\":2019,"
        + "\"endMonth\":11,\"endYear\":2024,"
        + "\"companyImage\":{\"mediaId\":\"1880000000000000000\","
        + "\"url\":\"https://pbs.twimg.com/media/company.jpg\"},"
        + "\"companyUser\":{\"id\":\"9876543210\",\"username\":\"exampleorg\",\"name\":\"Example Org\","
        + "\"profilePicture\":\"https://pbs.twimg.com/profile_images/1/logo_normal.jpg\","
        + "\"profilePictureOriginal\":\"https://pbs.twimg.com/profile_images/1/logo.jpg\","
        + "\"verifiedType\":\"Business\"}}";

    const string CurrentRole =
        "{\"id\":\"1454\",\"title\":\"Founder\",\"companyName\":\"New Co\",\"startMonth\":1,\"startYear\":2025}";

    static readonly Dictionary<
        string,
        Func<string, IReadOnlyList<UserWorkExperienceEntry>?>
    > Profiles = new()
    {
        ["UserProfile"] = (json) => Read<UserProfile>(Profile + json).WorkExperience,
        ["Creator"] = (json) => Read<Creator>(Profile + json).WorkExperience,
        ["CommunityMembersFacepile"] = (json) =>
            Read<CommunityMembersFacepile>(Profile + json).WorkExperience,
        ["TweetAuthor"] = (json) => Read<TweetAuthor>(Profile + json).WorkExperience,
    };

    static T Read<T>(string fields)
        where T : ModelBase => ReadJson<T>("{" + fields + "}");

    static T ReadJson<T>(string json)
        where T : ModelBase
    {
        var model = JsonSerializer.Deserialize<T>(json, ModelBase.SerializerOptions);
        Assert.NotNull(model);
        model.Validate();
        return model;
    }

    public static TheoryData<string> ProfileNames() => new(Profiles.Keys);

    [Fact]
    public void EveryProfileModelIsListed()
    {
        Assert.Equal(4, Profiles.Count);
    }

    [Theory]
    [MemberData(nameof(ProfileNames))]
    public void AProfileReadsEachRoleInItsWorkHistory(string profile)
    {
        var roles = Profiles[profile](",\"workExperience\":[" + PastRole + "," + CurrentRole + "]");

        Assert.NotNull(roles);
        Assert.Equal(2, roles.Count);
        var past = roles[0];
        Assert.Equal(
            (
                "1453",
                "Staff Engineer",
                "Example Org",
                "FullTime",
                "Toronto",
                "Led the search team."
            ),
            (
                past.ID,
                past.Title,
                past.CompanyName,
                past.EmploymentType,
                past.Location,
                past.Description
            )
        );
        Assert.Equal(
            ((long?)3, (long?)2019, (long?)11, (long?)2024),
            (past.StartMonth, past.StartYear, past.EndMonth, past.EndYear)
        );
        Assert.NotNull(past.CompanyImage);
        Assert.Equal(
            ("1880000000000000000", "https://pbs.twimg.com/media/company.jpg"),
            (past.CompanyImage.MediaID, past.CompanyImage.Url)
        );
        Assert.NotNull(past.CompanyUser);
        Assert.Equal(
            (
                "9876543210",
                "exampleorg",
                "Example Org",
                "https://pbs.twimg.com/profile_images/1/logo_normal.jpg",
                "https://pbs.twimg.com/profile_images/1/logo.jpg",
                "Business"
            ),
            (
                past.CompanyUser.ID,
                past.CompanyUser.Username,
                past.CompanyUser.Name,
                past.CompanyUser.ProfilePicture,
                past.CompanyUser.ProfilePictureOriginal,
                past.CompanyUser.VerifiedType
            )
        );
        var current = roles[1];
        Assert.Equal(
            ("Founder", (long?)1, (long?)2025, (long?)null, (long?)null),
            (
                current.Title,
                current.StartMonth,
                current.StartYear,
                current.EndMonth,
                current.EndYear
            )
        );
        Assert.Null(current.CompanyImage);
        Assert.Null(current.CompanyUser);
    }

    [Theory]
    [MemberData(nameof(ProfileNames))]
    public void AProfileWithoutWorkHistoryReadsNone(string profile)
    {
        Assert.Null(Profiles[profile](""));
    }

    [Fact]
    public void ARoleBuiltInCodeSendsTheFieldsItSets()
    {
        var role = new UserWorkExperienceEntry
        {
            ID = "1453",
            Title = "Staff Engineer",
            CompanyName = "Example Org",
            EmploymentType = "FullTime",
            Location = "Toronto",
            Description = "Led the search team.",
            StartMonth = 3,
            StartYear = 2019,
            EndMonth = 11,
            EndYear = 2024,
            CompanyImage = new()
            {
                MediaID = "1880000000000000000",
                Url = "https://pbs.twimg.com/media/company.jpg",
            },
            CompanyUser = new()
            {
                ID = "9876543210",
                Username = "exampleorg",
                Name = "Example Org",
                ProfilePicture = "https://pbs.twimg.com/profile_images/1/logo_normal.jpg",
                ProfilePictureOriginal = "https://pbs.twimg.com/profile_images/1/logo.jpg",
                VerifiedType = "Business",
            },
        };
        var profile = new UserProfile
        {
            ID = "1",
            Name = "Someone",
            Username = "someone",
            WorkExperience = [role],
        };

        var read = ReadJson<UserProfile>(
            JsonSerializer.Serialize(profile, ModelBase.SerializerOptions)
        );

        Assert.Equal(profile, read);
        Assert.Equal(ReadJson<UserWorkExperienceEntry>(PastRole), role);
    }

    [Fact]
    public void FieldsSetToNullAreNotSent()
    {
        var role = new UserWorkExperienceEntry
        {
            ID = null,
            Title = null,
            CompanyName = null,
            EmploymentType = null,
            Location = null,
            Description = null,
            StartMonth = null,
            StartYear = null,
            EndMonth = null,
            EndYear = null,
            CompanyImage = null,
            CompanyUser = null,
        };
        var image = new UserWorkExperienceCompanyImage { MediaID = null, Url = null };
        var user = new UserWorkExperienceCompanyUser
        {
            ID = null,
            Username = null,
            Name = null,
            ProfilePicture = null,
            ProfilePictureOriginal = null,
            VerifiedType = null,
        };
        var profile = new UserProfile
        {
            ID = "1",
            Name = "Someone",
            Username = "someone",
            WorkExperience = null,
        };

        role.Validate();
        image.Validate();
        user.Validate();
        Assert.Empty(role.RawData);
        Assert.Empty(image.RawData);
        Assert.Empty(user.RawData);
        Assert.False(profile.RawData.ContainsKey("workExperience"));
    }

    [Fact]
    public void ACopyEqualsItsSource()
    {
        var role = ReadJson<UserWorkExperienceEntry>(PastRole);
        Assert.NotNull(role.CompanyImage);
        Assert.NotNull(role.CompanyUser);

        Assert.Equal(role, new UserWorkExperienceEntry(role));
        Assert.Equal(role, new UserWorkExperienceEntry(role.RawData));
        Assert.Equal(role.CompanyImage, new UserWorkExperienceCompanyImage(role.CompanyImage));
        Assert.Equal(
            role.CompanyImage,
            new UserWorkExperienceCompanyImage(role.CompanyImage.RawData)
        );
        Assert.Equal(role.CompanyUser, new UserWorkExperienceCompanyUser(role.CompanyUser));
        Assert.Equal(role.CompanyUser, new UserWorkExperienceCompanyUser(role.CompanyUser.RawData));
    }
}

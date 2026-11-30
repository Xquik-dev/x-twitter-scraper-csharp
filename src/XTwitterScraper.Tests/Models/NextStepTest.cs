// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Text.Json;
using XTwitterScraper.Core;
using XTwitterScraper.Models;
using XTwitterScraper.Models.X;
using XTwitterScraper.Models.X.Bookmarks;
using XTwitterScraper.Models.X.Dm;
using XTwitterScraper.Models.X.Spaces;
using XTwitterScraper.Models.X.Tweets;

namespace XTwitterScraper.Tests.Models;

public class NextStepTest
{
    const string Step = "Send the same request again with cursor set to next_cursor.";

    const string More =
        """{"has_next_page":true,"next_cursor":"DAACCgACGRElMJcAAA","next_step":"Send the same request again with cursor set to next_cursor."}""";

    const string Last = """{"has_next_page":false,"next_cursor":""}""";

    const string ErrorStep = "Send a league the API lists, then send the request again.";

    const string ErrorAnswer =
        """{"error":"invalid_league","message":"Unknown league.","next_step":"Send a league the API lists, then send the request again."}""";

    static readonly Dictionary<string, Func<string, string?>> Pages = new()
    {
        ["CommunityPage"] = (json) => Read<CommunityPage>(json).NextStep,
        ["PaginatedCommunityNotes"] = (json) => Read<PaginatedCommunityNotes>(json).NextStep,
        ["PaginatedJobs"] = (json) => Read<PaginatedJobs>(json).NextStep,
        ["PaginatedLists"] = (json) => Read<PaginatedLists>(json).NextStep,
        ["PaginatedTweets"] = (json) => Read<PaginatedTweets>(json).NextStep,
        ["PaginatedTweets2"] = (json) => Read<PaginatedTweets2>(json).NextStep,
        ["PaginatedUserIDs"] = (json) => Read<PaginatedUserIDs>(json).NextStep,
        ["PaginatedUsers"] = (json) => Read<PaginatedUsers>(json).NextStep,
        ["SportsGamePosts"] = (json) => Read<SportsGamePosts>(json).NextStep,
        ["TweetAnalysisPage"] = (json) => Read<TweetAnalysisPage>(json).NextStep,
        ["BookmarkRetrieveFoldersResponse"] = (json) =>
            Read<BookmarkRetrieveFoldersResponse>(json).NextStep,
        ["DmRetrieveHistoryResponse"] = (json) => Read<DmRetrieveHistoryResponse>(json).NextStep,
        ["SpaceSearchResponse"] = (json) => Read<SpaceSearchResponse>(json).NextStep,
        ["XGetNotificationsResponse"] = (json) => Read<XGetNotificationsResponse>(json).NextStep,
        ["XGetTrendsHistoryResponse"] = (json) => Read<XGetTrendsHistoryResponse>(json).NextStep,
        ["TweetGetRepliesResponse"] = (json) => Read<TweetGetRepliesResponse>(json).NextStep,
    };

    static T Read<T>(string json)
        where T : ModelBase
    {
        var model = JsonSerializer.Deserialize<T>(json, ModelBase.SerializerOptions);
        Assert.NotNull(model);
        return model;
    }

    public static TheoryData<string> PageNames() => new(Pages.Keys);

    [Theory]
    [MemberData(nameof(PageNames))]
    public void PageWithMoreReadsNextStep(string name)
    {
        Assert.Equal(Step, Pages[name](More));
    }

    [Theory]
    [MemberData(nameof(PageNames))]
    public void LastPageReadsNoNextStep(string name)
    {
        Assert.Null(Pages[name](Last));
    }

    [Fact]
    public void NextStepRoundTripsUnderItsWireName()
    {
        var page = new PaginatedTweets
        {
            HasNextPage = true,
            NextCursor = "DAACCgACGRElMJcAAA",
            Tweets = [],
            NextStep = Step,
        };

        var json = JsonSerializer.Serialize(page, ModelBase.SerializerOptions);
        var again = JsonSerializer.Deserialize<PaginatedTweets>(json, ModelBase.SerializerOptions);

        Assert.Contains($"\"next_step\":\"{Step}\"", json);
        Assert.Equal(Step, again?.NextStep);
    }

    [Fact]
    public void ErrorReadsNextStep()
    {
        Assert.Equal(ErrorStep, Read<Error>(ErrorAnswer).NextStep);
    }

    [Fact]
    public void ErrorWithoutNextStepReadsNull()
    {
        Assert.Null(Read<Error>("""{"error":"internal_error"}""").NextStep);
    }

    [Theory]
    [InlineData("invalid_language", LegacyErrorCode.InvalidLanguage, Code.InvalidLanguage)]
    [InlineData("invalid_league", LegacyErrorCode.InvalidLeague, Code.InvalidLeague)]
    [InlineData("invalid_game_id", LegacyErrorCode.InvalidGameID, Code.InvalidGameID)]
    [InlineData("unsupported_league", LegacyErrorCode.UnsupportedLeague, Code.UnsupportedLeague)]
    [InlineData("game_not_found", LegacyErrorCode.GameNotFound, Code.GameNotFound)]
    public void ErrorReadsEachNewCode(string wire, LegacyErrorCode legacy, Code structured)
    {
        var plain = Read<Error>($$"""{"error":"{{wire}}"}""");
        var typed = Read<Error>(
            $$$"""{"error":{"code":"{{{wire}}}","message":"m","type":"api_error"}}"""
        );

        Assert.True(plain.ErrorValue.TryPickLegacyErrorCode(out var plainCode));
        Assert.Equal(legacy, plainCode.Value());
        Assert.True(typed.ErrorValue.TryPickStructured(out var typedError));
        Assert.Equal(structured, typedError.Code.Value());
    }
}

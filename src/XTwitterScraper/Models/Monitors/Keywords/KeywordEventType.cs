// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using System = System;

namespace XTwitterScraper.Models.Monitors.Keywords;

[JsonConverter(typeof(KeywordEventTypeConverter))]
enum KeywordEventType
{
    TweetNew,
    TweetReply,
    TweetRetweet,
    TweetQuote,
    TweetMedia,
    TweetLink,
    TweetPoll,
    TweetMention,
    TweetHashtag,
    TweetLongform,
}

sealed class KeywordEventTypeConverter : JsonConverter<KeywordEventType>
{
    public override KeywordEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "tweet.new" => KeywordEventType.TweetNew,
            "tweet.reply" => KeywordEventType.TweetReply,
            "tweet.retweet" => KeywordEventType.TweetRetweet,
            "tweet.quote" => KeywordEventType.TweetQuote,
            "tweet.media" => KeywordEventType.TweetMedia,
            "tweet.link" => KeywordEventType.TweetLink,
            "tweet.poll" => KeywordEventType.TweetPoll,
            "tweet.mention" => KeywordEventType.TweetMention,
            "tweet.hashtag" => KeywordEventType.TweetHashtag,
            "tweet.longform" => KeywordEventType.TweetLongform,
            _ => (KeywordEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        KeywordEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                KeywordEventType.TweetNew => "tweet.new",
                KeywordEventType.TweetReply => "tweet.reply",
                KeywordEventType.TweetRetweet => "tweet.retweet",
                KeywordEventType.TweetQuote => "tweet.quote",
                KeywordEventType.TweetMedia => "tweet.media",
                KeywordEventType.TweetLink => "tweet.link",
                KeywordEventType.TweetPoll => "tweet.poll",
                KeywordEventType.TweetMention => "tweet.mention",
                KeywordEventType.TweetHashtag => "tweet.hashtag",
                KeywordEventType.TweetLongform => "tweet.longform",
                _ => throw new XTwitterScraperInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

static class KeywordEvents
{
    internal static IReadOnlyList<ApiEnum<string, EventType>> AsEvents(
        this ImmutableArray<ApiEnum<string, KeywordEventType>> events
    ) => [.. events.Select(item => new ApiEnum<string, EventType>(item.Json))];

    internal static void Validate(IReadOnlyList<ApiEnum<string, EventType>> events)
    {
        if (events.Count is < 1 or > 10)
        {
            throw new XTwitterScraperInvalidDataException("Choose 1 to 10 keyword events.");
        }

        foreach (var item in events)
        {
            new ApiEnum<string, KeywordEventType>(item.Json).Validate();
        }
    }
}

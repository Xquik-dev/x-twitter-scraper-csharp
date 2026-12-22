// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Models.Compose;

/// <summary>
/// A step that writes posts.
/// </summary>
[JsonConverter(typeof(ComposeWritingStepConverter))]
public enum ComposeWritingStep
{
    Reply,
    Quote,
    Humanize,
    Thread,
    Hooks,
}

sealed class ComposeWritingStepConverter : JsonConverter<ComposeWritingStep>
{
    public override ComposeWritingStep Read(
        ref Utf8JsonReader reader,
        global::System.Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => ComposeWritingStep.Reply,
            "quote" => ComposeWritingStep.Quote,
            "humanize" => ComposeWritingStep.Humanize,
            "thread" => ComposeWritingStep.Thread,
            "hooks" => ComposeWritingStep.Hooks,
            _ => (ComposeWritingStep)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ComposeWritingStep value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ComposeWritingStep.Reply => "reply",
                ComposeWritingStep.Quote => "quote",
                ComposeWritingStep.Humanize => "humanize",
                ComposeWritingStep.Thread => "thread",
                ComposeWritingStep.Hooks => "hooks",
                _ => throw new XTwitterScraperInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

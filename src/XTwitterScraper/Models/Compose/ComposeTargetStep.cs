// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Models.Compose;

/// <summary>
/// How a draft answers its target post.
/// </summary>
[JsonConverter(typeof(ComposeTargetStepConverter))]
public enum ComposeTargetStep
{
    Reply,
    Quote,
}

sealed class ComposeTargetStepConverter : JsonConverter<ComposeTargetStep>
{
    public override ComposeTargetStep Read(
        ref Utf8JsonReader reader,
        global::System.Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "reply" => ComposeTargetStep.Reply,
            "quote" => ComposeTargetStep.Quote,
            _ => (ComposeTargetStep)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ComposeTargetStep value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ComposeTargetStep.Reply => "reply",
                ComposeTargetStep.Quote => "quote",
                _ => throw new XTwitterScraperInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

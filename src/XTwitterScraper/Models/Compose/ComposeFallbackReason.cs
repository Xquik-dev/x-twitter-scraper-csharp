// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Models.Compose;

/// <summary>
/// Why a writing step returned no drafts.
/// </summary>
[JsonConverter(typeof(ComposeFallbackReasonConverter))]
public enum ComposeFallbackReason
{
    Unconfigured,
    InferenceUnavailable,
    DetectorUnavailable,
    VoiceGateUnavailable,
    AllCandidatesRejected,
}

sealed class ComposeFallbackReasonConverter : JsonConverter<ComposeFallbackReason>
{
    public override ComposeFallbackReason Read(
        ref Utf8JsonReader reader,
        global::System.Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "unconfigured" => ComposeFallbackReason.Unconfigured,
            "inference_unavailable" => ComposeFallbackReason.InferenceUnavailable,
            "detector_unavailable" => ComposeFallbackReason.DetectorUnavailable,
            "voice_gate_unavailable" => ComposeFallbackReason.VoiceGateUnavailable,
            "all_candidates_rejected" => ComposeFallbackReason.AllCandidatesRejected,
            _ => (ComposeFallbackReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ComposeFallbackReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ComposeFallbackReason.Unconfigured => "unconfigured",
                ComposeFallbackReason.InferenceUnavailable => "inference_unavailable",
                ComposeFallbackReason.DetectorUnavailable => "detector_unavailable",
                ComposeFallbackReason.VoiceGateUnavailable => "voice_gate_unavailable",
                ComposeFallbackReason.AllCandidatesRejected => "all_candidates_rejected",
                _ => throw new XTwitterScraperInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Text.Json;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Core;

static class UnionVariant
{
    internal static T? Read<T>(JsonElement element, JsonSerializerOptions options)
        where T : ModelBase
    {
        try
        {
            var variant = JsonSerializer.Deserialize<T>(element, options);
            variant?.Validate();
            return variant;
        }
        catch (Exception e) when (e is JsonException || e is XTwitterScraperInvalidDataException)
        {
            return null;
        }
    }
}

// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace XTwitterScraper.Core;

internal readonly record struct SseFrame(string? Event, string Data, string? ID);

internal static class SseParser
{
    internal static async IAsyncEnumerable<SseFrame> ParseAsync(
        Stream stream,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        using var reader = new StreamReader(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 4096,
            leaveOpen: true
        );
        string? eventName = null;
        string? lastId = null;
        var dataLines = new List<string>();
        var firstLine = true;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
#if NET
            var line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
#else
            var line = await reader.ReadLineAsync().ConfigureAwait(false);
#endif
            if (line == null)
            {
                break;
            }

            if (firstLine)
            {
                firstLine = false;
                if (line.Length > 0 && line[0] == '\uFEFF')
                {
                    line = line.Substring(1);
                }
            }

            if (line.Length == 0)
            {
                if (dataLines.Count > 0)
                {
                    yield return new SseFrame(eventName, string.Join("\n", dataLines), lastId);
                    dataLines.Clear();
                }
                eventName = null;
                continue;
            }

            if (line[0] == ':')
            {
                continue;
            }

            var colonIndex = line.IndexOf(':');
            string field;
            string value;
            if (colonIndex < 0)
            {
                field = line;
                value = string.Empty;
            }
            else
            {
                field = line.Substring(0, colonIndex);
                value = line.Substring(colonIndex + 1);
                if (value.Length > 0 && value[0] == ' ')
                {
                    value = value.Substring(1);
                }
            }

            switch (field)
            {
                case "event":
                    eventName = value;
                    break;
                case "data":
                    dataLines.Add(value);
                    break;
                case "id":
                    if (value.IndexOf('\0') < 0)
                    {
                        lastId = value;
                    }
                    break;
            }
        }

        if (dataLines.Count > 0)
        {
            yield return new SseFrame(eventName, string.Join("\n", dataLines), lastId);
        }
    }
}

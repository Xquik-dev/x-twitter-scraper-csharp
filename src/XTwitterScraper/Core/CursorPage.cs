// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Exceptions;

namespace XTwitterScraper.Core;

/// <summary>
/// A cursor-based page of items that implements <see cref="IPage{T}"/> for lazy auto-pagination.
/// </summary>
public sealed class CursorPage<T> : IPage<T>
{
    readonly bool _hasMore;
    readonly string? _nextCursor;
    readonly string? _previousCursor;
    readonly Func<string, CancellationToken, Task<CursorPage<T>>> _fetchNext;
    readonly Action _validate;

    public IReadOnlyList<T> Items { get; }

    public string? NextCursor => _nextCursor;

    public CursorPage(
        IReadOnlyList<T> items,
        bool hasMore,
        string? nextCursor,
        Func<string, CancellationToken, Task<CursorPage<T>>> fetchNext,
        Action? validate = null,
        string? previousCursor = null
    )
    {
        this.Items = items;
        this._hasMore = hasMore;
        this._nextCursor = nextCursor;
        this._fetchNext = fetchNext;
        this._validate = validate ?? (() => { });
        this._previousCursor = previousCursor;
    }

    public bool HasNext() =>
        this._hasMore
        && !string.IsNullOrEmpty(this._nextCursor)
        && !string.Equals(this._nextCursor, this._previousCursor, StringComparison.Ordinal);

    public async Task<IPage<T>> Next(CancellationToken cancellationToken = default)
    {
        if (!this.HasNext())
        {
            throw new XTwitterScraperInvalidDataException("Cannot fetch next page: no more pages.");
        }

        return await this._fetchNext(this._nextCursor!, cancellationToken).ConfigureAwait(false);
    }

    public void Validate() => this._validate();
}

internal static class CursorPagination
{
    internal static async IAsyncEnumerable<T> AutoPaginate<T>(
        Func<CancellationToken, Task<CursorPage<T>>> fetchFirstPage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var page = await fetchFirstPage(cancellationToken).ConfigureAwait(false);
        await foreach (
            var item in IPageExtensions.Paginate(page, cancellationToken).ConfigureAwait(false)
        )
        {
            yield return item;
        }
    }
}

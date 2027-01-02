// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace XTwitterScraper.Core;

/// <summary>
/// Describes an HTTP 402 Payment Required challenge returned by the API (x402 or MPP).
/// </summary>
public sealed record class PaymentChallenge
{
    public required HttpStatusCode StatusCode { get; init; }

    public string? PaymentRequiredHeader { get; init; }

    public string? WwwAuthenticateHeader { get; init; }

    public required string ResponseBody { get; init; }

    public required Uri RequestUri { get; init; }

    public required HttpMethod Method { get; init; }

    public decimal? MaxUsdPerCall { get; init; }
}

/// <summary>
/// Payment authorization headers returned by an <see cref="IPaymentHandler"/> to retry a 402 request.
/// </summary>
public sealed record class PaymentAuthorization
{
    public required IReadOnlyDictionary<string, string> Headers { get; init; }
}

/// <summary>
/// Pluggable handler invoked when a request receives HTTP 402 Payment Required.
/// </summary>
public interface IPaymentHandler
{
    /// <summary>
    /// Resolves an HTTP 402 payment challenge and returns headers to attach to the retry request,
    /// or <c>null</c> to decline payment and throw <see cref="Exceptions.XTwitterScraperPaymentRequiredException"/>.
    /// </summary>
    Task<PaymentAuthorization?> HandlePaymentRequiredAsync(
        PaymentChallenge challenge,
        CancellationToken cancellationToken = default
    );
}

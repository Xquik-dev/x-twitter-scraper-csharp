// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Net.Http;

namespace XTwitterScraper.Core;

/// <summary>
/// A class representing the SDK client configuration.
/// </summary>
public record struct ClientOptions()
{
    /// <summary>
    /// The default value used for <see cref="MaxRetries"/>.
    /// </summary>
    public static readonly int DefaultMaxRetries = 2;

    /// <summary>
    /// The default value used for <see cref="Timeout"/>.
    /// </summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(80);

    /// <summary>
    /// The HTTP client to use for making requests in the SDK.
    ///
    /// <para>Note: The HttpClient has a built-in timeout, which defaults to 100 seconds.
    /// When passing a custom HttpClient, this timeout may conflict with the SDK's
    /// own timeout handler and cause premature cancellation.</para>
    /// </summary>
    public HttpClient HttpClient { get; set; } =
        new(CreateDefaultHttpClientHandler())
        {
            Timeout = global::System.Threading.Timeout.InfiniteTimeSpan,
        };

    internal static HttpClientHandler CreateDefaultHttpClientHandler() =>
        new()
        {
            AllowAutoRedirect = false,
            AutomaticDecompression = DecompressionMethods.Available,
        };

    public override readonly string ToString() =>
        $"{nameof(ClientOptions)} {{ MaxRetries = {MaxRetries}, Timeout = {Timeout}, ResponseValidation = {ResponseValidation} }}";

    internal readonly bool HasSameOrigin(Uri? url) =>
        url is { IsAbsoluteUri: true }
        && url.Scheme is "http" or "https"
        && Uri.TryCreate(this.BaseUrl, UriKind.Absolute, out var origin)
        && url.Scheme == origin.Scheme
        && url.Port == origin.Port
        && HasNoUserInfo(url)
        && HasNoUserInfo(origin)
        && string.Equals(url.IdnHost, origin.IdnHost, StringComparison.OrdinalIgnoreCase);

    static bool HasNoUserInfo(Uri uri) =>
        string.IsNullOrEmpty(
            uri.GetComponents(
                UriComponents.UserInfo | UriComponents.KeepDelimiter,
                UriFormat.Unescaped
            )
        );

    Lazy<string> _baseUrl = new(() =>
        Environment.GetEnvironmentVariable("X_TWITTER_SCRAPER_BASE_URL")
        ?? EnvironmentUrl.Production
    );

    /// <summary>
    /// The base URL to use for every request.
    ///
    /// <para>Defaults to the production environment: <see cref="EnvironmentUrl.Production"/></para>
    /// </summary>
    public string BaseUrl
    {
        readonly get { return _baseUrl.Value; }
        set { _baseUrl = new(() => value); }
    }

    /// <summary>
    /// Whether to validate response bodies before returning them.
    ///
    /// <para>Defaults to false, which means the shape of the response body will not be validated upfront.
    /// Instead, validation will only occur for the parts of the response body that are accessed.</para>
    ///
    /// <para>Note that when set to true, the response body is only validated if the response is
    /// deserialized. Methods that don't eagerly deserialize the response, such as those on
    /// <see cref="IXTwitterScraperClient.WithRawResponse"/>, don't perform validation until deserialization
    /// is triggered.</para>
    /// </summary>
    public bool ResponseValidation { get; set; } = false;

    /// <summary>
    /// The maximum number of times to retry failed requests, with a short exponential backoff between requests.
    ///
    /// <para>
    /// Only the following error types are retried:
    /// <list type="bullet">
    ///   <item>Connection errors (for example, due to a network connectivity problem)</item>
    ///   <item>408 Request Timeout</item>
    ///   <item>409 Conflict</item>
    ///   <item>429 Rate Limit</item>
    ///   <item>5xx Internal</item>
    /// </list>
    /// </para>
    ///
    /// <para>The API may also explicitly instruct the SDK to retry or not retry a request.</para>
    ///
    /// <para>Defaults to 2 when null. Set to 0 to
    /// disable retries, which also ignores API instructions to retry.</para>
    /// </summary>
    public int? MaxRetries { get; set; } = null;

    /// <summary>
    /// Sets the maximum time allowed for a complete HTTP call, not including retries.
    ///
    /// <para>This includes resolving DNS, connecting, writing the request body, server processing, as
    /// well as reading the response body.</para>
    ///
    /// <para>Defaults to <c>TimeSpan.FromSeconds(80)</c> when null.</para>
    /// </summary>
    public TimeSpan? Timeout { get; set; } = null;

    Lazy<string?> _apiKey = new(() =>
        Environment.GetEnvironmentVariable("X_TWITTER_SCRAPER_API_KEY")
    );
    public string? ApiKey
    {
        readonly get { return _apiKey.Value; }
        set { _apiKey = new(() => value); }
    }

    Lazy<string?> _bearerToken = new(() =>
        Environment.GetEnvironmentVariable("X_TWITTER_SCRAPER_BEARER_TOKEN")
    );

    /// <summary>
    /// OAuth 2.1 access token
    /// </summary>
    public string? BearerToken
    {
        readonly get { return _bearerToken.Value; }
        set { _bearerToken = new(() => value); }
    }

    /// <summary>
    /// Optional pluggable payment handler invoked on HTTP 402 Payment Required challenges (x402 or MPP).
    /// </summary>
    public IPaymentHandler? PaymentHandler { get; set; } = null;

    /// <summary>
    /// Optional maximum USD spend limit forwarded to <see cref="PaymentHandler"/> on each call.
    /// </summary>
    public decimal? MaxUsdPerCall { get; set; } = null;
}

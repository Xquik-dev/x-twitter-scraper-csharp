// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Services;

namespace XTwitterScraper;

/// <inheritdoc/>
public sealed class XTwitterScraperClient : IXTwitterScraperClient
{
    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string? ApiKey
    {
        get { return this._options.ApiKey; }
        init { this._options.ApiKey = value; }
    }

    /// <inheritdoc/>
    public string? BearerToken
    {
        get { return this._options.BearerToken; }
        init { this._options.BearerToken = value; }
    }

    /// <inheritdoc/>
    public IPaymentHandler? PaymentHandler
    {
        get { return this._options.PaymentHandler; }
        init { this._options.PaymentHandler = value; }
    }

    /// <inheritdoc/>
    public decimal? MaxUsdPerCall
    {
        get { return this._options.MaxUsdPerCall; }
        init { this._options.MaxUsdPerCall = value; }
    }

    readonly Lazy<IXTwitterScraperClientWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IXTwitterScraperClientWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    /// <inheritdoc/>
    public IXTwitterScraperClient WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new XTwitterScraperClient(modifier(this._options));
    }

    readonly Lazy<IAccountService> _account;
    public IAccountService Account
    {
        get { return _account.Value; }
    }

    readonly Lazy<ISubscribeService> _subscribe;
    public ISubscribeService Subscribe
    {
        get { return _subscribe.Value; }
    }

    readonly Lazy<IComposeService> _compose;
    public IComposeService Compose
    {
        get { return _compose.Value; }
    }

    readonly Lazy<IDraftService> _drafts;
    public IDraftService Drafts
    {
        get { return _drafts.Value; }
    }

    readonly Lazy<IStyleService> _styles;
    public IStyleService Styles
    {
        get { return _styles.Value; }
    }

    readonly Lazy<IRadarService> _radar;
    public IRadarService Radar
    {
        get { return _radar.Value; }
    }

    readonly Lazy<IActivityService> _activity;
    public IActivityService Activity
    {
        get { return _activity.Value; }
    }

    readonly Lazy<IMonitorService> _monitors;
    public IMonitorService Monitors
    {
        get { return _monitors.Value; }
    }

    readonly Lazy<IEventService> _events;
    public IEventService Events
    {
        get { return _events.Value; }
    }

    readonly Lazy<IExtractionService> _extractions;
    public IExtractionService Extractions
    {
        get { return _extractions.Value; }
    }

    readonly Lazy<IDrawService> _draws;
    public IDrawService Draws
    {
        get { return _draws.Value; }
    }

    readonly Lazy<IWebhookService> _webhooks;
    public IWebhookService Webhooks
    {
        get { return _webhooks.Value; }
    }

    readonly Lazy<IXService> _x;
    public IXService X
    {
        get { return _x.Value; }
    }

    readonly Lazy<ITrendService> _trends;
    public ITrendService Trends
    {
        get { return _trends.Value; }
    }

    readonly Lazy<ISupportService> _support;
    public ISupportService Support
    {
        get { return _support.Value; }
    }

    readonly Lazy<ICreditService> _credits;
    public ICreditService Credits
    {
        get { return _credits.Value; }
    }

    readonly Lazy<IGuestWalletService> _guestWallets;
    public IGuestWalletService GuestWallets
    {
        get { return _guestWallets.Value; }
    }

    public void Dispose() => this.HttpClient.Dispose();

    public XTwitterScraperClient()
    {
        _options = new();

        _withRawResponse = new(() => new XTwitterScraperClientWithRawResponse(this._options));
        _account = new(() => new AccountService(this));
        _subscribe = new(() => new SubscribeService(this));
        _compose = new(() => new ComposeService(this));
        _drafts = new(() => new DraftService(this));
        _styles = new(() => new StyleService(this));
        _radar = new(() => new RadarService(this));
        _monitors = new(() => new MonitorService(this));
        _activity = new(() => new ActivityService(this));
        _events = new(() => new EventService(this));
        _extractions = new(() => new ExtractionService(this));
        _draws = new(() => new DrawService(this));
        _webhooks = new(() => new WebhookService(this));
        _x = new(() => new XService(this));
        _trends = new(() => new TrendService(this));
        _support = new(() => new SupportService(this));
        _credits = new(() => new CreditService(this));
        _guestWallets = new(() => new GuestWalletService(this));
    }

    public XTwitterScraperClient(ClientOptions options)
        : this()
    {
        _options = options;
    }
}

/// <inheritdoc/>
public sealed class XTwitterScraperClientWithRawResponse : IXTwitterScraperClientWithRawResponse
{
#if NET
    static readonly Random Random = Random.Shared;
#else
    static readonly ThreadLocal<Random> _threadLocalRandom = new(() => new Random());

    static Random Random
    {
        get { return _threadLocalRandom.Value!; }
    }
#endif

    internal static HttpMethod PatchMethod = new("PATCH");

    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string? ApiKey
    {
        get { return this._options.ApiKey; }
        init { this._options.ApiKey = value; }
    }

    /// <inheritdoc/>
    public string? BearerToken
    {
        get { return this._options.BearerToken; }
        init { this._options.BearerToken = value; }
    }

    /// <inheritdoc/>
    public IPaymentHandler? PaymentHandler
    {
        get { return this._options.PaymentHandler; }
        init { this._options.PaymentHandler = value; }
    }

    /// <inheritdoc/>
    public decimal? MaxUsdPerCall
    {
        get { return this._options.MaxUsdPerCall; }
        init { this._options.MaxUsdPerCall = value; }
    }

    /// <inheritdoc/>
    public IXTwitterScraperClientWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new XTwitterScraperClientWithRawResponse(modifier(this._options));
    }

    readonly Lazy<IAccountServiceWithRawResponse> _account;
    public IAccountServiceWithRawResponse Account
    {
        get { return _account.Value; }
    }

    readonly Lazy<ISubscribeServiceWithRawResponse> _subscribe;
    public ISubscribeServiceWithRawResponse Subscribe
    {
        get { return _subscribe.Value; }
    }

    readonly Lazy<IComposeServiceWithRawResponse> _compose;
    public IComposeServiceWithRawResponse Compose
    {
        get { return _compose.Value; }
    }

    readonly Lazy<IDraftServiceWithRawResponse> _drafts;
    public IDraftServiceWithRawResponse Drafts
    {
        get { return _drafts.Value; }
    }

    readonly Lazy<IStyleServiceWithRawResponse> _styles;
    public IStyleServiceWithRawResponse Styles
    {
        get { return _styles.Value; }
    }

    readonly Lazy<IRadarServiceWithRawResponse> _radar;
    public IRadarServiceWithRawResponse Radar
    {
        get { return _radar.Value; }
    }

    readonly Lazy<IActivityServiceWithRawResponse> _activity;
    public IActivityServiceWithRawResponse Activity
    {
        get { return _activity.Value; }
    }

    readonly Lazy<IMonitorServiceWithRawResponse> _monitors;
    public IMonitorServiceWithRawResponse Monitors
    {
        get { return _monitors.Value; }
    }

    readonly Lazy<IEventServiceWithRawResponse> _events;
    public IEventServiceWithRawResponse Events
    {
        get { return _events.Value; }
    }

    readonly Lazy<IExtractionServiceWithRawResponse> _extractions;
    public IExtractionServiceWithRawResponse Extractions
    {
        get { return _extractions.Value; }
    }

    readonly Lazy<IDrawServiceWithRawResponse> _draws;
    public IDrawServiceWithRawResponse Draws
    {
        get { return _draws.Value; }
    }

    readonly Lazy<IWebhookServiceWithRawResponse> _webhooks;
    public IWebhookServiceWithRawResponse Webhooks
    {
        get { return _webhooks.Value; }
    }

    readonly Lazy<IXServiceWithRawResponse> _x;
    public IXServiceWithRawResponse X
    {
        get { return _x.Value; }
    }

    readonly Lazy<ITrendServiceWithRawResponse> _trends;
    public ITrendServiceWithRawResponse Trends
    {
        get { return _trends.Value; }
    }

    readonly Lazy<ISupportServiceWithRawResponse> _support;
    public ISupportServiceWithRawResponse Support
    {
        get { return _support.Value; }
    }

    readonly Lazy<ICreditServiceWithRawResponse> _credits;
    public ICreditServiceWithRawResponse Credits
    {
        get { return _credits.Value; }
    }

    readonly Lazy<IGuestWalletServiceWithRawResponse> _guestWallets;
    public IGuestWalletServiceWithRawResponse GuestWallets
    {
        get { return _guestWallets.Value; }
    }

    static bool IsIdempotentSafeMethod(HttpMethod method) =>
        method == HttpMethod.Get
        || method == HttpMethod.Head
        || method == HttpMethod.Options
        || method == HttpMethod.Trace;

    /// <inheritdoc/>
    public async Task<HttpResponse> Execute<T>(
        HttpRequest<T> request,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        var maxRetries = request.Params.BodyCanRetry()
            ? this.MaxRetries ?? ClientOptions.DefaultMaxRetries
            : 0;
        var idempotencyKey = IsIdempotentSafeMethod(request.Method)
            ? null
            : Guid.NewGuid().ToString("D");
        IReadOnlyDictionary<string, string>? paymentHeaders = null;
        var paymentAttempted = false;
        var retries = 0;
        while (true)
        {
            HttpResponse? response = null;
            try
            {
                response = await ExecuteOnce(
                        request,
                        retries,
                        idempotencyKey,
                        paymentHeaders,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                if (++retries > maxRetries || !ShouldRetry(e))
                {
                    throw;
                }
            }

            if (
                response != null
                && response.StatusCode == HttpStatusCode.PaymentRequired
                && !paymentAttempted
                && this._options.PaymentHandler != null
                && request.Params.BodyCanRetry()
            )
            {
                paymentAttempted = true;
                string challengeBody;
                try
                {
                    challengeBody = await response
                        .ReadAsString(cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (HttpRequestException e)
                {
                    response.Dispose();
                    throw new XTwitterScraperIOException("I/O Exception", e);
                }

                var paymentRequired = response.TryGetHeaderValues(
                    "PAYMENT-REQUIRED",
                    out var prValues
                )
                    ? string.Join(", ", prValues)
                    : null;
                var wwwAuthenticate = response.TryGetHeaderValues(
                    "WWW-Authenticate",
                    out var waValues
                )
                    ? string.Join(", ", waValues)
                    : null;
                var challenge = new PaymentChallenge
                {
                    StatusCode = response.StatusCode,
                    PaymentRequiredHeader = paymentRequired,
                    WwwAuthenticateHeader = wwwAuthenticate,
                    ResponseBody = challengeBody,
                    RequestUri = request.Params.Url(this._options),
                    Method = request.Method,
                    MaxUsdPerCall = this._options.MaxUsdPerCall,
                };
                response.Dispose();

                var authorization = await this
                    ._options.PaymentHandler.HandlePaymentRequiredAsync(
                        challenge,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
                if (authorization != null && authorization.Headers.Count > 0)
                {
                    paymentHeaders = authorization.Headers;
                    continue;
                }

                throw XTwitterScraperExceptionFactory.CreateApiException(
                    HttpStatusCode.PaymentRequired,
                    challengeBody
                );
            }

            if (response != null && (++retries > maxRetries || !ShouldRetry(response)))
            {
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                try
                {
                    throw XTwitterScraperExceptionFactory.CreateApiException(
                        response.StatusCode,
                        await response.ReadAsString(cancellationToken).ConfigureAwait(false)
                    );
                }
                catch (HttpRequestException e)
                {
                    throw new XTwitterScraperIOException("I/O Exception", e);
                }
                finally
                {
                    response.Dispose();
                }
            }

            var backoff = ComputeRetryBackoff(retries, response);
            response?.Dispose();
            await Task.Delay(backoff, cancellationToken).ConfigureAwait(false);
        }
    }

    async Task<HttpResponse> ExecuteOnce<T>(
        HttpRequest<T> request,
        int retryCount,
        string? idempotencyKey,
        IReadOnlyDictionary<string, string>? extraHeaders,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        var url = request.Params.Url(this._options);
        if (!this._options.HasSameOrigin(url))
        {
            throw new XTwitterScraperInvalidDataException(
                "Request URI must match the configured base URL origin."
            );
        }

        using HttpRequestMessage requestMessage = new(request.Method, url)
        {
            Content = request.Params.BodyContent(),
        };
        request.Params.AddHeadersToRequest(requestMessage, this._options);
        if (extraHeaders != null)
        {
            foreach (var header in extraHeaders)
            {
                requestMessage.Headers.Remove(header.Key);
                requestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }
        if (idempotencyKey != null && !requestMessage.Headers.Contains("Idempotency-Key"))
        {
            requestMessage.Headers.Add("Idempotency-Key", idempotencyKey);
        }
        if (!requestMessage.Headers.Contains("x-stainless-retry-count"))
        {
            requestMessage.Headers.Add("x-stainless-retry-count", retryCount.ToString());
        }
        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        HttpResponseMessage responseMessage;
        try
        {
            cts.CancelAfter(this.Timeout ?? ClientOptions.DefaultTimeout);
            responseMessage = await this
                .HttpClient.SendAsync(
                    requestMessage,
                    HttpCompletionOption.ResponseHeadersRead,
                    cts.Token
                )
                .ConfigureAwait(false);
        }
        catch (HttpRequestException e)
        {
            cts.Dispose();
            throw new XTwitterScraperIOException("I/O exception", e);
        }
        catch
        {
            cts.Dispose();
            throw;
        }
        return new()
        {
            RawMessage = responseMessage,
            CancellationToken = cts.Token,
            CancellationSource = cts,
        };
    }

    internal static TimeSpan ComputeRetryBackoff(int retries, HttpResponse? response)
    {
        TimeSpan? apiBackoff = ParseRetryAfterMsHeader(response) ?? ParseRetryAfterHeader(response);
        if (
            apiBackoff != null
            && apiBackoff > TimeSpan.Zero
            && apiBackoff < TimeSpan.FromMinutes(1)
        )
        {
            return (TimeSpan)apiBackoff;
        }

        var backoffSeconds = Math.Min(0.5 * Math.Pow(2.0, retries - 1), 8.0);
        var jitter = 1.0 - 0.25 * Random.NextDouble();
        return TimeSpan.FromSeconds(backoffSeconds * jitter);
    }

    internal static TimeSpan? ParseRetryAfterMsHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After-Ms", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (
            float.TryParse(
                headerValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var retryAfterMs
            )
            && !float.IsNaN(retryAfterMs)
            && !float.IsInfinity(retryAfterMs)
            && retryAfterMs >= TimeSpan.MinValue.TotalMilliseconds
            && retryAfterMs <= TimeSpan.MaxValue.TotalMilliseconds
        )
        {
            return TimeSpan.FromMilliseconds(retryAfterMs);
        }

        return null;
    }

    internal static TimeSpan? ParseRetryAfterHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (
            float.TryParse(
                headerValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var retryAfterSeconds
            )
            && !float.IsNaN(retryAfterSeconds)
            && !float.IsInfinity(retryAfterSeconds)
            && retryAfterSeconds >= TimeSpan.MinValue.TotalSeconds
            && retryAfterSeconds <= TimeSpan.MaxValue.TotalSeconds
        )
        {
            return TimeSpan.FromSeconds(retryAfterSeconds);
        }
        else if (
            DateTimeOffset.TryParse(
                headerValue,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces
                    | DateTimeStyles.AssumeUniversal
                    | DateTimeStyles.AdjustToUniversal,
                out var retryAfterDate
            )
        )
        {
            return retryAfterDate - DateTimeOffset.UtcNow;
        }

        return null;
    }

    internal static bool ShouldRetry(HttpResponse response)
    {
        if (
            response.TryGetHeaderValues("X-Should-Retry", out var headerValues)
            && bool.TryParse(Enumerable.FirstOrDefault(headerValues), out var shouldRetry)
        )
        {
            return shouldRetry;
        }

        return (int)response.StatusCode switch
        {
            408 or 409 or 429 or >= 500 => true,
            _ => false,
        };
    }

    internal static bool ShouldRetry(Exception e)
    {
        return e is IOException || e is XTwitterScraperIOException;
    }

    public void Dispose() => this.HttpClient.Dispose();

    public XTwitterScraperClientWithRawResponse()
    {
        _options = new();

        _account = new(() => new AccountServiceWithRawResponse(this));
        _subscribe = new(() => new SubscribeServiceWithRawResponse(this));
        _compose = new(() => new ComposeServiceWithRawResponse(this));
        _drafts = new(() => new DraftServiceWithRawResponse(this));
        _styles = new(() => new StyleServiceWithRawResponse(this));
        _radar = new(() => new RadarServiceWithRawResponse(this));
        _monitors = new(() => new MonitorServiceWithRawResponse(this));
        _activity = new(() => new ActivityServiceWithRawResponse(this));
        _events = new(() => new EventServiceWithRawResponse(this));
        _extractions = new(() => new ExtractionServiceWithRawResponse(this));
        _draws = new(() => new DrawServiceWithRawResponse(this));
        _webhooks = new(() => new WebhookServiceWithRawResponse(this));
        _x = new(() => new XServiceWithRawResponse(this));
        _trends = new(() => new TrendServiceWithRawResponse(this));
        _support = new(() => new SupportServiceWithRawResponse(this));
        _credits = new(() => new CreditServiceWithRawResponse(this));
        _guestWallets = new(() => new GuestWalletServiceWithRawResponse(this));
    }

    public XTwitterScraperClientWithRawResponse(ClientOptions options)
        : this()
    {
        _options = options;
    }
}

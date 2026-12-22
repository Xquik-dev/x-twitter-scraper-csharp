// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Threading;
using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Models.Webhooks;
using Webhooks = XTwitterScraper.Models.Webhooks;

namespace XTwitterScraper.Services;

/// <summary>
/// Webhook endpoint management and delivery
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions.</para>
/// </summary>
public interface IWebhookService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IWebhookServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IWebhookService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create webhook
    /// </summary>
    Task<WebhookCreateResponse> Create(
        WebhookCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update webhook
    /// </summary>
    Task<Webhook> Update(
        WebhookUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(WebhookUpdateParams, CancellationToken)"/>
    Task<Webhook> Update(
        string id,
        WebhookUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List webhooks
    /// </summary>
    Task<WebhookListResponse> List(
        WebhookListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Deactivate webhook
    /// </summary>
    Task<WebhookDeactivateResponse> Deactivate(
        WebhookDeactivateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Deactivate(WebhookDeactivateParams, CancellationToken)"/>
    Task<WebhookDeactivateResponse> Deactivate(
        string id,
        WebhookDeactivateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List webhook deliveries
    /// </summary>
    Task<WebhookListDeliveriesResponse> ListDeliveries(
        WebhookListDeliveriesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListDeliveries(WebhookListDeliveriesParams, CancellationToken)"/>
    Task<WebhookListDeliveriesResponse> ListDeliveries(
        string id,
        WebhookListDeliveriesParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Queue past webhook events for delivery again
    /// </summary>
    Task<WebhookReplayResponse> Replay(
        WebhookReplayParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Replay(WebhookReplayParams, CancellationToken)"/>
    Task<WebhookReplayResponse> Replay(
        string id,
        WebhookReplayParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Test and resume webhook endpoint
    /// </summary>
    Task<WebhookResumeResponse> Resume(
        WebhookResumeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Resume(WebhookResumeParams, CancellationToken)"/>
    Task<WebhookResumeResponse> Resume(
        string id,
        WebhookResumeParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Test webhook endpoint
    /// </summary>
    Task<WebhookTestResponse> Test(
        WebhookTestParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Test(WebhookTestParams, CancellationToken)"/>
    Task<WebhookTestResponse> Test(
        string id,
        WebhookTestParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a t.me link to @XquikBot that connects a Telegram chat to the account's monitor events. Opening it &amp; pressing Start connects the chat, which then gets each alert as a message. Alerts that wait together come as 1 digest. A busy chat gets 5 quick messages, then 1 every 30 s. Only 1 message a minute rings. The link works once, within 15 minutes. The chat appears in the webhook list with the URL `telegram:&lt;chat ID&gt;`, with deliveries, retries &amp; resume as any webhook. In the chat, /stop pauses its alerts. It costs no credits.
    /// </summary>
    Task<Webhooks::WebhookCreateTelegramLinkResponse> CreateTelegramLink(
        Webhooks::WebhookCreateTelegramLinkParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IWebhookService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IWebhookServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IWebhookServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhooks</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Create(WebhookCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookCreateResponse>> Create(
        WebhookCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /webhooks/{id}</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Update(WebhookUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Webhook>> Update(
        WebhookUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(WebhookUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Webhook>> Update(
        string id,
        WebhookUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhooks</c>, but is otherwise the
    /// same as <see cref="IWebhookService.List(WebhookListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookListResponse>> List(
        WebhookListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /webhooks/{id}</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Deactivate(WebhookDeactivateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookDeactivateResponse>> Deactivate(
        WebhookDeactivateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Deactivate(WebhookDeactivateParams, CancellationToken)"/>
    Task<HttpResponse<WebhookDeactivateResponse>> Deactivate(
        string id,
        WebhookDeactivateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhooks/{id}/deliveries</c>, but is otherwise the
    /// same as <see cref="IWebhookService.ListDeliveries(WebhookListDeliveriesParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookListDeliveriesResponse>> ListDeliveries(
        WebhookListDeliveriesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListDeliveries(WebhookListDeliveriesParams, CancellationToken)"/>
    Task<HttpResponse<WebhookListDeliveriesResponse>> ListDeliveries(
        string id,
        WebhookListDeliveriesParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhooks/{id}/replay</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Replay(WebhookReplayParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookReplayResponse>> Replay(
        WebhookReplayParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Replay(WebhookReplayParams, CancellationToken)"/>
    Task<HttpResponse<WebhookReplayResponse>> Replay(
        string id,
        WebhookReplayParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhooks/{id}/resume</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Resume(WebhookResumeParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookResumeResponse>> Resume(
        WebhookResumeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Resume(WebhookResumeParams, CancellationToken)"/>
    Task<HttpResponse<WebhookResumeResponse>> Resume(
        string id,
        WebhookResumeParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhooks/{id}/test</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Test(WebhookTestParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookTestResponse>> Test(
        WebhookTestParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Test(WebhookTestParams, CancellationToken)"/>
    Task<HttpResponse<WebhookTestResponse>> Test(
        string id,
        WebhookTestParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhooks/telegram</c>, but is otherwise the
    /// same as <see cref="IWebhookService.CreateTelegramLink(Webhooks::WebhookCreateTelegramLinkParams, CancellationToken)"/>
    /// </summary>
    Task<HttpResponse<Webhooks::WebhookCreateTelegramLinkResponse>> CreateTelegramLink(
        Webhooks::WebhookCreateTelegramLinkParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

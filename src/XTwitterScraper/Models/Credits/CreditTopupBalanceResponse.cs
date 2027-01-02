// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using XTwitterScraper.Core;

namespace XTwitterScraper.Models.Credits;

[JsonConverter(
    typeof(JsonModelConverter<CreditTopupBalanceResponse, CreditTopupBalanceResponseFromRaw>)
)]
public sealed record class CreditTopupBalanceResponse : JsonModel
{
    /// <summary>
    /// Stable first-party Xquik redirect URL for the active Stripe Checkout session.
    /// </summary>
    public required string RedirectUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("redirect_url");
        }
        init { this._rawData.Set("redirect_url", value); }
    }

    /// <summary>
    /// Same stable first-party Xquik redirect URL as redirect_url. The response
    /// never exposes a raw Stripe Checkout URL.
    /// </summary>
    public required string Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// Currency the checkout charges.
    /// </summary>
    public ApiEnum<string, global::XTwitterScraper.Models.Currency>? ChargedCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, global::XTwitterScraper.Models.Currency>
            >("chargedCurrency");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("chargedCurrency", value);
        }
    }

    /// <summary>
    /// Amount the checkout charges before tax, in the currency's smallest unit. JPY and KRW have no decimals, so 1580 JPY is ¥1,580.
    /// </summary>
    public long? ChargedMinorUnits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("chargedMinorUnits");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("chargedMinorUnits", value);
        }
    }

    /// <summary>
    /// Authenticated URL to poll for checkout session status.
    /// </summary>
    public string? StatusUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status_url");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status_url", value);
        }
    }

    /// <summary>
    /// Current checkout session status.
    /// </summary>
    public ApiEnum<string, Status>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Status>>("status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// Seconds to wait before polling status_url again while processing, or null when terminal.
    /// </summary>
    public long? PollAfterSeconds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("poll_after_seconds");
        }
        init { this._rawData.Set("poll_after_seconds", value); }
    }

    /// <summary>
    /// Maximum number of status_url poll attempts while processing, or 0 when terminal.
    /// </summary>
    public long? MaxPollAttempts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("maxPollAttempts");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("maxPollAttempts", value);
        }
    }

    /// <summary>
    /// True only when the paid credit grant for the authenticated account is visible.
    /// </summary>
    public bool? GrantVisible
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("grantVisible");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("grantVisible", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.RedirectUrl;
        _ = this.Url;
        this.ChargedCurrency?.Validate();
        _ = this.ChargedMinorUnits;
        _ = this.StatusUrl;
        this.Status?.Validate();
        _ = this.PollAfterSeconds;
        _ = this.MaxPollAttempts;
        _ = this.GrantVisible;
    }

    public CreditTopupBalanceResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditTopupBalanceResponse(CreditTopupBalanceResponse creditTopupBalanceResponse)
        : base(creditTopupBalanceResponse) { }
#pragma warning restore CS8618

    public CreditTopupBalanceResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditTopupBalanceResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditTopupBalanceResponseFromRaw.FromRawUnchecked"/>
    public static CreditTopupBalanceResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditTopupBalanceResponseFromRaw : IFromRawJson<CreditTopupBalanceResponse>
{
    /// <inheritdoc/>
    public CreditTopupBalanceResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditTopupBalanceResponse.FromRawUnchecked(rawData);
}

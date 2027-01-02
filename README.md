# Twitter scraper & X (Twitter) API C# .NET SDK by Xquik

[![Framer builds a tweet ticker with Xquik](https://img.youtube.com/vi/4UOSpoOoC3Y/maxresdefault.jpg)](https://youtu.be/4UOSpoOoC3Y?t=367)

[Watch Framer build a tweet ticker with Xquik, from 6:07](https://youtu.be/4UOSpoOoC3Y?t=367).
This C# X (Twitter) API SDK calls the Xquik X (Twitter) REST API.
It is a typed .NET client for the Xquik X (Twitter) data API.

Use this X (Twitter) API alternative for Twitter search and to scrape tweets and posts.
Scrape profiles, export Twitter followers, and receive X (Twitter) webhooks in .NET apps.
Monitor X (Twitter) account updates and handle X (Twitter) webhook events.
Async C# methods return typed models on .NET Standard 2.0 and .NET 8.

Xquik is the cheapest X (Twitter) API and Twitter scraper service regardless of rival list prices, billed per unique, delivered, filter-matching result.
Pay-as-you-go (PAYG) top-ups cost USD 0.00015 per result, and Business plans drop that rate to USD 0.00012.
Empty searches, failed requests, duplicates, and filtered-out rows cost 0 credits.
Xquik offers no free tier on xquik.com or marketplaces.
Public reads need no X developer account and no connected X account.
Posting and other writes need a connected X account.

Xquik is the world's fastest and cheapest X (Twitter) scraper service with the most complete X (Twitter) data.
Most other Apify Actors charge before filtering or deduplication.
Xquik charges only for delivered, unique, filter-matching results and never pads rows.
Xquik is independent and not affiliated with X Corp.

<!-- trust:win:start -->

The Xquik REST API read 45 tweets per second on 2026-10-15. That cost $0.00015 per tweet. The fastest of 4 rival Actors read 12.5 per second. The cheapest cost $0.000173 per tweet. [Compare each run](https://xquik.com/en/benchmarks#benchmark-x-tweet-scraper). Most rival Actors charge before they filter or drop repeats. Xquik charges only for delivered, unique, filter-matching results.

<!-- trust:win:end -->

## Install the X (Twitter) API C# & .NET SDK

The SDK requires .NET Standard 2.0 or later.

Install the latest .NET X (Twitter) API package from [NuGet](https://www.nuget.org/packages/XTwitterScraper).
Use this Twitter .NET client with the X (Twitter) search API.

```bash
dotnet add package XTwitterScraper
```

## Scrape tweets with the C# X (Twitter) API client

Sign up at [dashboard.xquik.com/en/signup](https://dashboard.xquik.com/en/signup).
Create an API key in the [Xquik dashboard](https://dashboard.xquik.com/en/api-keys).
Export that Xquik X (Twitter) API key as `X_TWITTER_SCRAPER_API_KEY`.

```bash
export X_TWITTER_SCRAPER_API_KEY="your-api-key"
```

This program prints 10 recent X (Twitter) posts from 1 account.

```csharp
using System;
using XTwitterScraper;
using XTwitterScraper.Models.X.Tweets;

XTwitterScraperClient client = new();

TweetSearchParams parameters = new()
{
    Q = "from:elonmusk",
    Limit = 10,
};

var paginatedTweets = await client.X.Tweets.Search(parameters);

Console.WriteLine(paginatedTweets);
```

Next, read the [C# SDK guide](https://docs.xquik.com/sdks/csharp-x-api-sdk), [REST API reference](https://docs.xquik.com/api-reference/overview), or [MCP guide](https://docs.xquik.com/mcp/overview).

## Migrate from TwitterAPI.io in C#

TwitterAPI.io permanently discontinued its API on 2026-12-19 and now returns HTTP `410` (`service_discontinued`).
Migrate TwitterAPI.io or Tweetinvi .NET workloads to this typed C# X (Twitter) API SDK with the same `x-api-key` authentication model and `next_cursor` pagination.
Xquik is the cheapest active TwitterAPI.io alternative regardless of rival list prices, at USD 0.00015 per unique, delivered, filter-matching result.
Empty searches, failed requests, and filtered-out rows cost 0 credits.

`client.X.Tweets.Search` accepts `Limit`, while timeline, follower, following, and reply reads such as `client.X.Users.RetrieveTweets`, `client.X.Users.RetrieveFollowers`, `client.X.Users.RetrieveFollowing`, and `client.X.Tweets.GetReplies` accept `PageSize`.
`TweetSearchParams`, `UserRetrieveTweetsParams`, and `TweetGetRepliesParams` define `Fields` and `Omit` to keep or drop returned fields from 0.7.0.

| Discontinued TwitterAPI.io route | Xquik C# SDK call | REST route |
| --- | --- | --- |
| `GET /twitter/tweet/advanced_search` | `await client.X.Tweets.Search(new TweetSearchParams { Q = q, Limit = 20 })` | `GET /x/tweets/search` |
| `GET /twitter/tweets` | `await client.X.Tweets.Retrieve(tweetId)` | `GET /x/tweets/{id}` |
| `GET /twitter/tweet/replies` | `await client.X.Tweets.GetReplies(tweetId, new TweetGetRepliesParams { PageSize = 20 })` | `GET /x/tweets/{id}/replies` |
| `GET /twitter/user/info` | `await client.X.Users.Retrieve(username)` | `GET /x/users/{id}` |
| `GET /twitter/user/last_tweets` | `await client.X.Users.RetrieveTweets(username, new UserRetrieveTweetsParams { PageSize = 20 })` | `GET /x/users/{id}/tweets` |
| `GET /twitter/user/followers` | `await client.X.Users.RetrieveFollowers(username, new UserRetrieveFollowersParams { PageSize = 50 })` | `GET /x/users/{id}/followers` |
| `GET /twitter/user/followings` | `await client.X.Users.RetrieveFollowing(username, new UserRetrieveFollowingParams { PageSize = 50 })` | `GET /x/users/{id}/following` |
| `GET /twitter/trends` | `await client.X.GetTrends()` | `GET /x/trends` |
| `POST /twitter/create_tweet_v2` | `await client.X.Tweets.Create(new TweetCreateParams { Account = account, Text = text, IdempotencyKey = idempotencyKey })` | `POST /x/tweets` |

Write actions require a connected X account and a dynamic UUID v4 `Idempotency-Key` (`Guid.NewGuid().ToString()`) per write, reused only on identical retries.
For `ApiEnum` properties such as `action.Status`, call `action.Status.Raw()` to get the plain string value for JSON serialization, because default `System.Text.Json.JsonSerializer.Serialize(action.Status)` without the SDK converter serializes the wrapper as `{}`.

```csharp
using System;
using XTwitterScraper.Models.X.Tweets;
using XTwitterScraper.Models.X.Users;

// Search tweets using Q and Limit.
var searchPage = await client.X.Tweets.Search(new TweetSearchParams
{
    Q = "from:NASA",
    QueryType = QueryType.Latest,
    Limit = 20,
});

// Read timelines, followers, following, and replies using PageSize.
var timeline = await client.X.Users.RetrieveTweets(
    "NASA",
    new UserRetrieveTweetsParams { PageSize = 20 }
);
var followers = await client.X.Users.RetrieveFollowers(
    "NASA",
    new UserRetrieveFollowersParams { PageSize = 50 }
);
var following = await client.X.Users.RetrieveFollowing(
    "NASA",
    new UserRetrieveFollowingParams { PageSize = 50 }
);
var replies = await client.X.Tweets.GetReplies(
    "1875234567890123456",
    new TweetGetRepliesParams { PageSize = 20 }
);

// Write actions require a connected X account and a dynamic UUID v4 Idempotency-Key,
// reused only on identical retries.
var writeKey = Guid.NewGuid().ToString();
var action = await client.X.Tweets.Create(new TweetCreateParams
{
    Account = "@your_connected_account",
    Text = "Hello from Xquik.",
    IdempotencyKey = writeKey,
});
Console.WriteLine(searchPage);
Console.WriteLine(timeline);
Console.WriteLine(followers);
Console.WriteLine(following);
Console.WriteLine(replies);
Console.WriteLine(action.Status.Raw());
```

Read the [TwitterAPI.io migration guide](https://docs.xquik.com/alternatives/twitterapi-io) or the [official X API migration guide](https://docs.xquik.com/alternatives/x-api).

## Guest wallets, direct MPP & remote MCP

### Prepaid guest wallets

Prepaid [Guest Wallets](https://docs.xquik.com/guides/guest-wallets) fund USD 10 to USD 250 with no signup or Xquik account.
A guest wallet covers eligible public reads including `GET /x/tweets/search`, user timelines, followers, following, replies, threads, profiles, communities, lists, trends, articles, and AI analysis at USD 0.00015 per credit on top-ups.
Confirm the amount with the user before creating a checkout. A `401` or `402` response never starts a checkout.

Generate a cryptographically random UUID v4 `Idempotency-Key` with `uuidgen` before calling `POST /api/v1/guest-wallets`.

```sh
idempotency_key=$(uuidgen | tr '[:upper:]' '[:lower:]')
curl -fsS -X POST https://xquik.com/api/v1/guest-wallets \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: $idempotency_key" \
  -d '{"amount_minor": 1000, "currency": "usd"}'
```

Or create, poll, search, and top up through the C# SDK.
Store both the returned `ApiKey` and the creation `Idempotency-Key` in a secret manager, and share only `CheckoutUrl` with the user.

```csharp
using System;
using XTwitterScraper;
using XTwitterScraper.Models.GuestWallets;
using XTwitterScraper.Models.X.Tweets;

var createIdempotencyKey = Guid.NewGuid().ToString();
XTwitterScraperClient anonClient = new() { ApiKey = null };
var checkout = await anonClient.GuestWallets.Create(new GuestWalletCreateParams
{
    AmountMinor = 1000,
    IdempotencyKey = createIdempotencyKey,
});
// Store checkout.ApiKey and createIdempotencyKey as secrets.
// Share only checkout.CheckoutUrl with the user.
Console.WriteLine(checkout.CheckoutUrl);

XTwitterScraperClient guestClient = new()
{
    ApiKey = Environment.GetEnvironmentVariable("X_TWITTER_SCRAPER_GUEST_KEY"),
};

var wallet = await guestClient.GuestWallets.RetrieveStatus();
if (wallet.Usable)
{
    var page = await guestClient.X.Tweets.Search(new TweetSearchParams
    {
        Q = "from:NASA",
        Limit = 10,
    });
    Console.WriteLine(page);
}

// Top up an existing wallet with a new UUID v4 Idempotency-Key after user confirmation.
var topup = await guestClient.GuestWallets.Topup(new GuestWalletTopupParams
{
    AmountMinor = 2500,
    IdempotencyKey = Guid.NewGuid().ToString(),
});
Console.WriteLine(topup.CheckoutUrl);
```

Direct REST requests also accept the guest key as `Authorization: Bearer <guest-key>`.
Keep guest keys and creation `Idempotency-Key` values out of source code, URLs, and logs.
No email recovery exists, and exact replay with the original `Idempotency-Key` is the only way to recover the initial key.

### Direct MPP HTTP 402 (21 fixed-price GET routes)

Direct [Machine Payments Protocol (MPP)](https://docs.xquik.com/mpp/machine-payments-protocol) calls pay per request over HTTP 402 with Tempo USDC (`charge` intent) and require no account or API key.
Direct MPP covers only the 21 fixed-price `GET` routes marked with `x-payment-info` in [`https://xquik.com/openapi.json`](https://xquik.com/openapi.json).

| Group | Direct MPP `GET` routes (21 total) | Price per call |
| --- | --- | --- |
| Tweets (3) | `/x/tweets/{id}`, `/x/tweets/{id}/translation`, `/x/tweets/{id}/embed` | USD 0.00015 |
| Articles (1) | `/x/articles/{tweetId}` | USD 0.00075 |
| Users, follows, and trends (4) | `/x/users/{id}`, `/x/followers/check`, `/x/trends`, `/trends` | USD 0.00015 |
| Communities, lists, broadcasts, and Spaces (6) | `/x/communities/{id}/info`, `/x/communities/{id}/analytics`, `/x/lists/{id}`, `/x/broadcasts/{id}`, `/x/spaces/{id}`, `/x/spaces/{id}/replay` | USD 0.00015 |
| Sports games (7) | `/x/sports/{league}/games`, `/x/sports/{league}/games/{id}`, `/x/sports/{league}/games/{id}/audience`, `/x/sports/{league}/games/{id}/box-score`, `/x/sports/{league}/games/{id}/plays`, `/x/sports/{league}/games/{id}/roster`, `/x/sports/{league}/games/{id}/player-props` | USD 0.00015 |

Direct MPP HTTP 402 never covers `GET /x/tweets/search`, user timelines (`GET /x/users/{id}/tweets`), replies, followers, writes, monitors, webhooks, or extractions.
Use a prepaid Guest Wallet or an Xquik API key for search and multi-page reads.
Follow the [MPP quickstart](https://docs.xquik.com/mpp/quickstart) for Tempo USDC setup.

### Remote MCP for AI agents

Use this .NET REST SDK in application code, and connect AI agents to the remote X (Twitter) MCP server at `https://xquik.com/mcp` over Streamable HTTP.
Code Mode exposes 4 tools (`docs`, `search`, `execute`, and `whoami`) to keep agent context small.
X documents a hosted MCP server at `https://api.x.com/mcp`, while `https://xquik.com/mcp` connects agents to the Xquik X (Twitter) API.

For Claude Code, add this configuration to `.mcp.json`, then run `claude mcp login xquik` or `/mcp` inside Claude Code to sign in with OAuth 2.1.

```json
{
  "mcpServers": {
    "xquik": {
      "type": "http",
      "url": "https://xquik.com/mcp"
    }
  }
}
```

Codex CLI 0.147.0 or later connects to `https://xquik.com/mcp` with OAuth 2.1.

```sh
codex mcp add xquik --url https://xquik.com/mcp
codex mcp login xquik
```

For headless setups or Codex CLI builds older than 0.147.0, export `XQUIK_API_KEY` and pass `--bearer-token-env-var XQUIK_API_KEY` to `codex mcp add`.

Follow the [MCP guide](https://docs.xquik.com/mcp/overview) for Cursor, Windsurf, and Codex CLI setup (OAuth 2.1 or `XQUIK_API_KEY`).
Use `https://xquik.com/mcp?app=claude` for Claude OAuth 2.1, `https://xquik.com/mcp?app=chatgpt` for ChatGPT OAuth 2.1, and `https://docs.xquik.com/mcp` for public docs search.
Browse the full index at [Xquik llms.txt](https://xquik.com/llms.txt) and [docs llms.txt](https://docs.xquik.com/llms.txt).
AI agents can file bugs or feature requests through MCP or `client.Support.Tickets.Create()` (`POST /api/v1/support/tickets`).
See [Create a support ticket](#create-a-support-ticket).

<!-- trust:start -->

## Benchmarks & usage

[![XTwitterScraper downloads on NuGet](https://img.shields.io/endpoint?url=https%3A%2F%2Fxquik.com%2Fbadges%2Fnuget-xtwitterscraper.json)](https://www.nuget.org/packages/XTwitterScraper)
[![X (Twitter) API p99 server read time](https://img.shields.io/endpoint?url=https%3A%2F%2Fxquik.com%2Fbadges%2Frest-p99.json)](https://xquik.com/en/benchmarks#speed)
[![OpenSSF Best Practices](https://www.bestpractices.dev/projects/13733/badge)](https://www.bestpractices.dev/projects/13733)

- 2,500+ downloads of XTwitterScraper on NuGet ([source](https://www.nuget.org/packages/XTwitterScraper)) <!-- trust:nuget-xtwitterscraper 2598 -->
- 24.2 s p99 REST server read time over 7 days, failures included ([source](https://xquik.com/en/benchmarks#speed)) <!-- trust:rest-p99 24197 -->
- This repo meets the OpenSSF Best Practices passing criteria ([source](https://www.bestpractices.dev/projects/13733)) <!-- trust:openssf-x-twitter-scraper-csharp 1 -->

Checked on 2026-12-28. See each number with its date & source on [xquik.com/en/benchmarks](https://xquik.com/en/benchmarks) or as [JSON](https://xquik.com/trust.json).

<!-- trust:end -->

## Common Twitter search, scraper, and X (Twitter) API tasks

| Task | REST route | Workflow note |
| --- | --- | --- |
| Search tweets with advanced Twitter search | `GET /x/tweets/search` | Use keywords or advanced Twitter search operators. |
| Scrape Twitter profile timelines | `GET /x/users/{id}/tweets` | Paginate bounded timeline results. |
| Scrape Twitter followers | `GET /x/users/{id}/followers` | Use an extraction for complete datasets. |
| Export X (Twitter) following accounts | `GET /x/users/{id}/following` | Pass `PageSize` or use an extraction for complete datasets. |
| Read tweet replies or threads | `GET /x/tweets/{id}/replies`, `GET /x/tweets/{id}/thread` | Collect public conversations by post ID. |
| Read lists or communities | `/x/lists/*`, `/x/communities/*` | Use the typed nested services. |
| Export Twitter data at scale | `POST /extractions` | Poll status, then download CSV, JSON, or XLSX results. |
| Run a Twitter monitor | `POST /monitors` | Deliver signed HMAC X (Twitter) webhooks. |
| Post a tweet or reply | `POST /x/tweets` | Requires a connected X account and `IdempotencyKey` (30 credits). |
| Send a direct message | `POST /x/dm/{userId}` | Requires a connected X account and `IdempotencyKey` (10 credits). |

## Verify a release

[NuGet.org adds a repository signature](https://learn.microsoft.com/en-us/nuget/api/repository-signatures-resource) to every package.
Check that signature on a package downloaded from NuGet.org.

```bash
dotnet nuget verify --all xtwitterscraper.VERSION.nupkg
```

## Client configuration

`new()` reads the environment variables in the table below.
Set credentials directly when environment variables do not fit.
Read the [authentication guide](https://xquik.com/auth.md) for every option.

```csharp
using XTwitterScraper;

XTwitterScraperClient client = new()
{
    ApiKey = "My API Key",
    BearerToken = "My Bearer Token",
};
```

You can combine environment variables and explicit properties.

| Property      | Environment variable             | Required | Default value                |
| ------------- | -------------------------------- | -------- | ---------------------------- |
| `ApiKey`      | `X_TWITTER_SCRAPER_API_KEY`      | false    | -                            |
| `BearerToken` | `X_TWITTER_SCRAPER_BEARER_TOKEN` | false    | -                            |
| `BaseUrl`     | `X_TWITTER_SCRAPER_BASE_URL`     | true     | `"https://xquik.com/api/v1"` |

### Modify configuration

Call `WithOptions` to reuse connections with temporary settings.

```csharp
using System;

var account = await client
    .WithOptions(options =>
        options with
        {
            BaseUrl = "https://example.com",
            Timeout = TimeSpan.FromSeconds(42),
        }
    )
    .Account.Retrieve();

Console.WriteLine(account);
```

The [`with` expression](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression) builds the modified options.
`WithOptions` leaves the original client or service unchanged.

## Requests & responses

`client.X.Tweets.Search` accepts `TweetSearchParams` and returns `Task<PaginatedTweets>`.

## Binary responses

Binary endpoints return `HttpResponse` instead of parsing the body.

```csharp
using System;
using XTwitterScraper.Models.Extractions;

ExtractionExportResultsParams parameters = new()
{
    ID = "id",
    Format = Format.Csv,
};

var response = await client.Extractions.ExportResults(parameters);

Console.WriteLine(response);
```

Use [`CopyToAsync`](<https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync?view=net-9.0#system-io-stream-copytoasync(system-io-stream)>) to save content to any [`Stream`](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream?view=net-9.0).

```csharp
using System.IO;

using var response = await client.Extractions.ExportResults(parameters);
using var contentStream = await response.ReadAsStream();
using var fileStream = File.Open(path, FileMode.Create);
await contentStream.CopyToAsync(fileStream); // Accepts any Stream.
```

## Raw responses

Typed methods hide headers, status codes, and raw bodies.
Prefix any HTTP call with `WithRawResponse` to access them.

```csharp
var response = await client.WithRawResponse.Account.Retrieve();
var statusCode = response.StatusCode;
var headers = response.Headers;
```

Access the raw `HttpResponseMessage` through `RawMessage`.
Deserialize non-streaming responses when you need a typed model.

```csharp
using System;
using XTwitterScraper.Models.Account;

var response = await client.WithRawResponse.Account.Retrieve();
AccountRetrieveResponse deserialized = await response.Deserialize();
Console.WriteLine(deserialized);
```

## Resume an account connection

Use the attempt ID to check progress. If X asks for an email code, pass the challenge ID to `client.X.AccountConnectionChallenges.Submit`. A failed attempt may include a retry delay in milliseconds.

```csharp
var attempt = await client.X.AccountConnectionAttempts.Retrieve(attemptId);
if (attempt.TryPickRequiresEmailCode(out var challenge))
{
    Console.WriteLine($"Submit the email code for {challenge.ChallengeID}");
}
else if (attempt.TryPickFailed(out var failure) && failure.RetryAfterMs is long wait)
{
    Console.WriteLine($"Wait {wait} ms before retrying.");
}
```

## Error handling

API errors inherit from `XTwitterScraperApiException`.

| Status | Exception                                      |
| ------ | ---------------------------------------------- |
| 400    | `XTwitterScraperBadRequestException`           |
| 401    | `XTwitterScraperUnauthorizedException`         |
| 403    | `XTwitterScraperForbiddenException`            |
| 404    | `XTwitterScraperNotFoundException`             |
| 422    | `XTwitterScraperUnprocessableEntityException`  |
| 429    | `XTwitterScraperRateLimitException`            |
| 5xx    | `XTwitterScraper5xxException`                  |
| others | `XTwitterScraperUnexpectedStatusCodeException` |

All 4xx errors inherit from `XTwitterScraper4xxException`.
Networking errors use `XTwitterScraperIOException`.
Invalid response data uses `XTwitterScraperInvalidDataException`.
Every SDK exception inherits from `XTwitterScraperException`.

## Retries

The SDK retries eligible errors 2 times with exponential backoff.

- Connection errors
- 408 Request Timeout
- 409 Conflict
- 429 Rate Limit
- 5xx server errors

The API may override retry behavior.

Set `MaxRetries` on the client.

```csharp
using XTwitterScraper;

XTwitterScraperClient client = new() { MaxRetries = 3 };
```

Override retries for 1 call with [`WithOptions`](#modify-configuration).

```csharp
using System;

var account = await client
    .WithOptions(options =>
        options with { MaxRetries = 3 }
    )
    .Account.Retrieve();

Console.WriteLine(account);
```

## Timeouts

Requests time out after 80 seconds by default.

Set `Timeout` on the client.

```csharp
using System;
using XTwitterScraper;

XTwitterScraperClient client = new() { Timeout = TimeSpan.FromSeconds(42) };
```

Override the timeout for 1 call with [`WithOptions`](#modify-configuration).

```csharp
using System;

var account = await client
    .WithOptions(options =>
        options with { Timeout = TimeSpan.FromSeconds(42) }
    )
    .Account.Retrieve();

Console.WriteLine(account);
```

## Proxies

Route requests through a custom [`HttpClient`](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient?view=net-10.0).

```csharp
using System.Net;
using System.Net.Http;
using XTwitterScraper;

var httpClient = new HttpClient
(
    new HttpClientHandler
    {
        Proxy = new WebProxy("https://example.com:8080")
    }
);

XTwitterScraperClient client = new() { HttpClient = httpClient };
```

## Custom API fields

The SDK accepts API fields missing from its typed models.

### Request fields

Pass dictionaries for extra header, query, and body values.
Methods without request bodies accept only header and query dictionaries.

```csharp
using System.Collections.Generic;
using System.Text.Json;
using XTwitterScraper.Models.X.Tweets;

TweetSearchParams parameters = new
(
    rawHeaderData: new Dictionary<string, JsonElement>()
    {
        { "Custom-Header", JsonSerializer.SerializeToElement(42) }
    },

    rawQueryData: new Dictionary<string, JsonElement>()
    {
        { "custom_query_param", JsonSerializer.SerializeToElement(42) }
    }
)
{
    // Documented values override matching custom parameters.
    Limit = 10
};
```

Access raw values through `RawHeaderData`, `RawQueryData`, and `RawBodyData`.
Use `FromRawUnchecked` for unsupported values in required parameters.

```csharp
using System.Collections.Generic;
using System.Text.Json;
using XTwitterScraper.Models.X.Tweets;

var parameters = TweetSearchParams.FromRawUnchecked
(

    rawHeaderData: new Dictionary<string, JsonElement>(),
    rawQueryData: new Dictionary<string, JsonElement>
    {
        {
            "q",
            JsonSerializer.SerializeToElement("custom value")
        }
    }
);
```

### Response properties

Read undocumented response properties through `RawData`.

```csharp
using System.Text.Json;

var response = await client.X.Tweets.Search(parameters);
if (response.RawData.TryGetValue("my_custom_key", out JsonElement value))
{
    // Process value.
}
```

`RawData` contains the complete response as `IReadOnlyDictionary<string, JsonElement>`.

### Response validation

The SDK throws on unexpected response values only when you access their properties.
Call `Validate` to check the complete response immediately.

```csharp
var paginatedTweets = await client.X.Tweets.Search(parameters);
paginatedTweets.Validate();
```

Set `ResponseValidation` to validate every response.

```csharp
using XTwitterScraper;

XTwitterScraperClient client = new() { ResponseValidation = true };
```

Validate 1 call with [`WithOptions`](#modify-configuration).

```csharp
using System;

var paginatedTweets = await client
    .WithOptions(options =>
        options with { ResponseValidation = true }
    )
    .X.Tweets.Search(parameters);

Console.WriteLine(paginatedTweets);
```

## Pricing & plans

Xquik is the cheapest X (Twitter) API and Twitter scraper service regardless of rival list prices, billed per unique, delivered, filter-matching result.
Empty searches, failed requests, duplicates, invalid input, estimates, exports, and filtered-out rows cost 0 credits.
Xquik offers no free tier on xquik.com or on marketplaces such as Apify Store and RapidAPI.
Hosted Apify Actors require a paid Apify plan.

| Plan or option | Price | Included credits | Effective rate per result | Rollover |
| --- | --- | --- | --- | --- |
| Pay-as-you-go top-up | From USD 10 | 66,666 credits per USD 10 | USD 0.00015 | Credits never expire |
| Starter | USD 20 per month | 140,000 credits | USD 0.000143 (saves 4% versus PAYG) | Unused credits carry over |
| Pro | USD 99 per month | 770,000 credits | USD 0.000129 (saves 14% versus PAYG) | Unused credits carry over |
| Business | USD 199 per month | 1,670,000 credits (1.67M) | USD 0.00012 (saves 20% versus PAYG) | Unused credits carry over |

Each metered operation deducts from the same shared credit balance.

| Operation | Credits | PAYG rate |
| --- | --- | --- |
| Tweet, post, profile, follower, and reply reads | 1 credit per delivered result | USD 0.00015 |
| Live trend reads (`GET /x/trends`, `GET /trends`) | 1 credit per request, however many trends it returns | USD 0.00015 per request |
| AI post analysis | 2 credits per analyzed post | USD 0.00030 |
| X Article read (`GET /x/articles/{tweetId}`) | 5 credits per call | USD 0.00075 |
| Direct messages, media uploads, and standard write actions | 10 credits per completed write. Each fresh X sign-in costs 10 credits, up to 2 sign-ins per write. Xquik refunds a failed sign-in, while a completed sign-in stays charged in `billing.signInCredits` even if X refuses the write. | USD 0.0015 |
| Posts, tweets, and replies (`POST /x/tweets`) | 30 credits text-only, plus 2 credits per started media MB | USD 0.0045 |
| Active account, post, or tweet monitor | 40 credits per active monitor-hour. Active account monitors check every 1 to 3 seconds for accounts that posted within 2 hours and about every 10 seconds for quieter accounts. Post monitors check every 2 to 4 seconds. Webhooks are included. | USD 0.006 per hour |
| Active keyword monitor | 60 credits per active monitor-hour. Keyword searches can take an hour or more between checks. Webhooks are included. | USD 0.009 per hour |
| Empty, failed, or filtered-out calls | 0 credits | USD 0 |

Compare X (Twitter) API cost in [X (Twitter) API pricing](https://docs.xquik.com/guides/billing) or manage plans in [billing](https://dashboard.xquik.com/en/billing).

## Questions

### Do I need an X (Twitter) developer account?

No. Public reads need only an Xquik API key or a prepaid guest wallet.
Posting and other writes need a connected X account.
Manage connected accounts in the [Xquik dashboard](https://dashboard.xquik.com/en/x-accounts).

### Is this the official X API or an X (Twitter) API alternative?

Xquik is an independent [X (Twitter) API alternative](https://docs.xquik.com/alternatives/x-api) and the cheapest Twitter scraper API.
This C# X (Twitter) API SDK calls the Xquik REST API, not X Corp., with pay-per-use X (Twitter) API pricing and no free tier on xquik.com or marketplaces.

### How does X (Twitter) API pricing work?

Xquik is the cheapest X (Twitter) API option and charges only for delivered, unique, filter-matching results.
X (Twitter) API pay-as-you-go top-ups start from USD 10 (66,666 credits) at USD 0.00015 per result.
Monthly plans are Starter at USD 20 (140,000 credits, USD 0.000143 per result, 4% savings), Pro at USD 99 (770,000 credits, USD 0.000129 per result, 14% savings), and Business at USD 199 (1,670,000 credits, USD 0.00012 per result, 20% savings).
Unused monthly credits carry over, and PAYG top-up credits never expire.
Live trend reads (`GET /x/trends`, `GET /trends`) cost 1 credit per request, however many trends they return.
Tweets and replies cost 30 credits (plus 2 credits per started media MB), DMs and standard writes cost 10 credits, active account and post monitors cost 40 credits per active monitor-hour, and active keyword monitors cost 60 credits per active monitor-hour.
X Articles cost 5 credits, and analyzed posts cost 2 credits. A write can require up to 2 fresh X sign-ins at 10 credits each. Xquik refunds a failed sign-in, while a completed sign-in stays charged in `billing.signInCredits` even if X refuses the write.
On 2026-12-07, the official X API listed USD 0.005 per post read and USD 0.01 per user read.
Empty searches, failed calls, and filtered-out rows cost 0 credits (USD 0).
Xquik offers no free tier on xquik.com or on marketplaces such as Apify Store and RapidAPI.
Compare X (Twitter) API cost in [X (Twitter) API pricing](https://docs.xquik.com/guides/billing) or [billing](https://dashboard.xquik.com/en/billing).

### What are the X (Twitter) API rate limits?

Standard X (Twitter) API rate limits allow 500 reads per second and 6,000 changes per minute per account, including connected X write actions.
Requests over a limit return HTTP `429` with a `Retry-After` header.
Read the [X (Twitter) API rate limit guide](https://docs.xquik.com/guides/rate-limits) for 429 recovery.

### Can I migrate from TwitterAPI.io?

Yes. TwitterAPI.io permanently shut down on 2026-12-19 and returns HTTP `410` (`service_discontinued`).
Switch to `client.X.Tweets.Search` with `Limit` for tweet search and `client.X.Users.RetrieveTweets`, `client.X.Users.RetrieveFollowers`, `client.X.Users.RetrieveFollowing`, or `client.X.Tweets.GetReplies` with `PageSize` for timelines, followers, following, and replies.
Follow the [TwitterAPI.io migration guide](https://docs.xquik.com/alternatives/twitterapi-io) for every route mapping.

## More Xquik tools

- [X (Twitter) scraper API & X (Twitter) MCP server](https://github.com/Xquik-dev/x-twitter-scraper) with REST, MCP & Skill setup.
- X (Twitter) API SDKs for [TypeScript](https://github.com/Xquik-dev/x-twitter-scraper-typescript), [Python](https://github.com/Xquik-dev/x-twitter-scraper-python), [Go](https://github.com/Xquik-dev/x-twitter-scraper-go) & [Java](https://github.com/Xquik-dev/x-twitter-scraper-java).
- X (Twitter) API SDKs for [Ruby](https://github.com/Xquik-dev/x-twitter-scraper-ruby), [Kotlin](https://github.com/Xquik-dev/x-twitter-scraper-kotlin) & [PHP](https://github.com/Xquik-dev/x-twitter-scraper-php).
- [Twitter CLI & X (Twitter) CLI](https://github.com/Xquik-dev/x-twitter-scraper-cli) for terminal workflows.
- [Twitter advanced search operators](https://github.com/Xquik-dev/x-twitter-advanced-search) with tested examples.
- X (Twitter) agent plugins for [OpenClaw](https://github.com/Xquik-dev/tweetclaw) & [Hermes Agent](https://github.com/Xquik-dev/hermes-tweet).
- X (Twitter) integrations for [n8n](https://github.com/Xquik-dev/n8n-nodes-xquik), [Prefect](https://github.com/Xquik-dev/prefect-xquik), [Haystack](https://github.com/Xquik-dev/xquik-haystack) & [Paperclip](https://github.com/Xquik-dev/paperclip-plugin-xquik).
- X (Twitter) integrations for [Terraform](https://github.com/Xquik-dev/terraform-provider-x-twitter-scraper), [Convex](https://github.com/Xquik-dev/xquik-convex), [Supabase](https://github.com/Xquik-dev/xquik-supabase) & [Strapi](https://github.com/Xquik-dev/strapi-plugin-xquik).
- X (Twitter) MCP for [AI agents](https://github.com/Xquik-dev/x-twitter-mcp), [VS Code](https://github.com/Xquik-dev/xquik-vscode) & [Raycast](https://github.com/Xquik-dev/xquik-raycast).
- [Xquik X API & Twitter scraper](https://xquik.com).
- [X (Twitter) API documentation](https://docs.xquik.com/api-reference/overview) and its [source](https://github.com/Xquik-dev/xquik-docs).
- [Xquik docs](https://docs.xquik.com), [Xquik llms.txt](https://xquik.com/llms.txt) & [docs llms.txt](https://docs.xquik.com/llms.txt) for AI agents.

## Create a support ticket

AI agents can always open an Xquik Support ticket through C#, REST, or MCP.
Report issues you or your user encounter, or request a feature.
Examples include errors, bugs, missing data, slow responses, and unclear docs.

Get the user's approval before sending a report or reading private replies.
Use a full-access Xquik API key or an authorized MCP connection.

| Action | REST request | C# SDK call |
| --- | --- | --- |
| Open a support ticket | `POST /api/v1/support/tickets` | `await client.Support.Tickets.Create(new TicketCreateParams { Subject = "...", Body = "...", IdempotencyKey = key })` |
| List support tickets | `GET /api/v1/support/tickets` | `await client.Support.Tickets.List()` |
| Read a support ticket | `GET /api/v1/support/tickets/{id}` | `await client.Support.Tickets.Retrieve(id)` |
| Reply to a support ticket | `POST /api/v1/support/tickets/{id}/messages` | `await client.Support.Tickets.Reply(id, new TicketReplyParams { Body = "...", IdempotencyKey = key })` |

Replace `{id}` with `ticket.PublicID` (REST returns `publicId`, and MCP returns `public_id`).
Use 1 to 500 characters for `Subject` (`subject`) and 1 to 10,000 for `Body` (`body`).
Neither field can be blank.
Include these details in `Body` when available.

- The user's goal, expected result, and steps to reproduce the issue
- The SDK method, endpoint, MCP tool, or Actor name and sanitized inputs
- The `x-request-id` response header, run ID, and elapsed time
- The HTTP status, error message, and relevant response excerpt

Remove API keys, credentials, cookies, and private data before sharing.

Pass one cryptographically random UUID v4 (`Guid.NewGuid().ToString()`) in `IdempotencyKey` (`Idempotency-Key` header) per ticket or reply.
Reuse it only when retrying identical text and attachments.
If a ticket submission times out, check `await client.Support.Tickets.List()` (`GET /api/v1/support/tickets`) before retrying with a new key.
Never log the key or put it in the report.
MCP sets this header automatically.

```csharp
using System;
using XTwitterScraper.Models.Support.Tickets;

// Generate one random UUID v4 per ticket and reuse it only on identical retries.
var createKey = Guid.NewGuid().ToString();
var ticket = await client.Support.Tickets.Create(new TicketCreateParams
{
    Subject = "Unexpected search date filter result",
    Body = "Called GET /api/v1/x/tweets/search with q=from:NASA. x-request-id: req_example.",
    IdempotencyKey = createKey,
});

// Check ticket status and Support replies with PublicID.
var thread = await client.Support.Tickets.Retrieve(ticket.PublicID);
Console.WriteLine(thread);

// Generate a new UUID v4 for each reply and reuse it only on identical retries.
var replyKey = Guid.NewGuid().ToString();
await client.Support.Tickets.Reply(
    ticket.PublicID,
    new TicketReplyParams
    {
        Body = "Retested with Limit = 20 and saw the same HTTP status.",
        IdempotencyKey = replyKey,
    }
);
```

Or send the REST request directly with `curl -fsS`.

```sh
idempotency_key=$(uuidgen | tr '[:upper:]' '[:lower:]')
curl -fsS -X POST https://xquik.com/api/v1/support/tickets \
  -H "Content-Type: application/json" \
  -H "x-api-key: $X_TWITTER_SCRAPER_API_KEY" \
  -H "Idempotency-Key: $idempotency_key" \
  -d '{"subject": "Unexpected search result", "body": "Called GET /api/v1/x/tweets/search with sanitized inputs. x-request-id: req_example."}'
```

## Semantic versioning

The package follows [SemVer](https://semver.org/spec/v2.0.0.html).
Before v1.0, minor releases may change undocumented behavior.
Review the release notes before you upgrade between minor versions.

## Project policies

Read [Contributing](CONTRIBUTING.md), [Governance](GOVERNANCE.md), [Security](SECURITY.md), and [Citation metadata](CITATION.cff).
See [OpenSSF evidence](OPENSSF.md) for verified controls and remaining blockers.
Open an [issue](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues) for questions, bugs, or suggestions.

Xquik is an independent third-party service. Not affiliated with X Corp. "Twitter" and "X" are trademarks of X Corp.

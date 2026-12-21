# Twitter Scraper & X (Twitter) API C# .NET SDK by Xquik

[![Framer builds a tweet ticker with Xquik](https://img.youtube.com/vi/4UOSpoOoC3Y/maxresdefault.jpg)](https://youtu.be/4UOSpoOoC3Y?t=367)

[Watch Framer build a tweet ticker with Xquik, from 6:07](https://youtu.be/4UOSpoOoC3Y?t=367).
This C# X (Twitter) API SDK calls the Xquik X (Twitter) REST API.
It is a typed .NET client for the Xquik X (Twitter) data API.

Use this X (Twitter) API alternative for Twitter search and to scrape tweets.
Scrape profiles, export Twitter followers & receive X (Twitter) webhooks in .NET apps.
Monitor X (Twitter) account updates & handle X (Twitter) webhook events.
Async C# methods return typed models on .NET Standard 2.0 and .NET 8.
Pay-as-you-go reads cost $0.00015 per result.
Search tweets with no X (Twitter) developer account or connected X account.

Xquik is the world's fastest and cheapest X (Twitter) scraper service with the most complete X (Twitter) data.
Most other Apify Actors charge before filtering or deduplication.
Xquik charges only for delivered, unique, filter-matching results and never pads rows.
Xquik is independent and not affiliated with X Corp.

<!-- trust:win:start -->

The Xquik REST API read 45 tweets per second on 2026-10-15. That cost $0.15 per 1,000. The fastest of 4 rival Actors read 12.5 per second. The cheapest cost $0.173 per 1,000. [Compare each run](https://xquik.com/en/benchmarks#benchmark-x-tweet-scraper). Most rival Actors charge before they filter or drop repeats. Xquik charges only for delivered, unique, filter-matching results.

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

Next, read the [C# SDK guide](https://docs.xquik.com/sdks/csharp-x-api-sdk), [REST API reference](https://docs.xquik.com/api-reference/overview) or [MCP guide](https://docs.xquik.com/mcp/overview).

## Guest wallet & MPP accountless access

Prepaid [Guest Wallets](https://docs.xquik.com/guides/guest-wallets) start at $10 with no signup.
Eligible public reads cost $0.00015 per result through the Bearer flow.
Pass the key through `BearerToken`, then check wallet status or top up.

```csharp
XTwitterScraperClient guestClient = new()
{
    BearerToken = Environment.GetEnvironmentVariable("X_TWITTER_SCRAPER_BEARER_TOKEN"),
};

var wallet = await guestClient.GuestWallets.RetrieveStatus();
```

Keep guest keys out of source code, URLs, and logs.
For per-call HTTP 402 reads with Tempo USDC, follow the [MPP quickstart](https://docs.xquik.com/mpp/quickstart).
Use this .NET REST SDK in application code, and add `https://xquik.com/mcp` to MCP clients per the [MCP guide](https://docs.xquik.com/mcp/overview).

<!-- trust:start -->

## Benchmarks & usage

[![XTwitterScraper downloads on NuGet](https://img.shields.io/endpoint?url=https%3A%2F%2Fxquik.com%2Fbadges%2Fnuget-xtwitterscraper.json)](https://www.nuget.org/packages/XTwitterScraper)
[![X (Twitter) API p99 server read time](https://img.shields.io/endpoint?url=https%3A%2F%2Fxquik.com%2Fbadges%2Frest-p99.json)](https://xquik.com/en/benchmarks#speed)
[![OpenSSF Best Practices](https://www.bestpractices.dev/projects/13733/badge)](https://www.bestpractices.dev/projects/13733)

- 2,400+ downloads of XTwitterScraper on NuGet ([source](https://www.nuget.org/packages/XTwitterScraper)) <!-- trust:nuget-xtwitterscraper 2407 -->
- 24.2 s p99 REST server read time over 7 days, failures included ([source](https://xquik.com/en/benchmarks#speed)) <!-- trust:rest-p99 24197 -->
- This repo meets the OpenSSF Best Practices passing criteria ([source](https://www.bestpractices.dev/projects/13733)) <!-- trust:openssf-x-twitter-scraper-csharp 1 -->

Checked on 2026-12-21. See each number with its date & source on [xquik.com/en/benchmarks](https://xquik.com/en/benchmarks) or as [JSON](https://xquik.com/trust.json).

<!-- trust:end -->

## Common Twitter search, scraper & X (Twitter) API tasks

| Task | REST route | Workflow note |
| --- | --- | --- |
| Search tweets with advanced Twitter search | `GET /x/tweets/search` | Use keywords or advanced Twitter search operators. |
| Scrape Twitter profile timelines | `GET /x/users/{id}/tweets` | Paginate bounded timeline results. |
| Scrape Twitter followers | `GET /x/users/{id}/followers` | Use an extraction for complete datasets. |
| Export X (Twitter) following accounts | `GET /x/users/{id}/following` | Use an extraction for complete datasets. |
| Read a home timeline | `GET /x/timeline` | Connect an X account first. |
| Read lists or communities | `/x/lists/*`, `/x/communities/*` | Use the typed nested services. |
| Export Twitter data at scale | `POST /extractions` | Poll status, then download results. |
| Run a Twitter monitor | `POST /monitors` | Deliver signed HMAC X (Twitter) webhooks. |
| Post a tweet or reply | `POST /x/tweets` | Confirm the account and payload. |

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
    .Account.Retrieve(parameters);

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
    .Account.Retrieve(parameters);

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
    .Account.Retrieve(parameters);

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

## Questions

### Do I need an X (Twitter) developer account?

No. Run Twitter search and scrape tweets with only an Xquik API key.
Public reads need no connected X account.
Writes and private reads need a connected X account.
Private reads include bookmarks, notifications, home timeline & DM history.
Manage connected accounts in the [Xquik dashboard](https://dashboard.xquik.com/en/x-accounts).

### Is this the official X API or an X (Twitter) API alternative?

Xquik is an independent [X (Twitter) API alternative](https://docs.xquik.com/alternatives/x-api) and Twitter scraper API.
This C# X (Twitter) API SDK calls the Xquik REST API, not X Corp.

### How does X (Twitter) API pricing work?

Xquik charges only for delivered, unique, filter-matching results.
Monthly plans start from $20, with up to 20% volume discounts.
X (Twitter) API pay-as-you-go top-ups start from a $10 minimum.
Most reads cost 1 credit, or $0.00015 on top-ups.
Articles cost 5 credits, and analyzed posts cost 2 credits.
Active monitors cost 30 credits per active monitor-hour.
X sign-in costs 10 credits.
Compare X (Twitter) API cost in [X (Twitter) API pricing](https://docs.xquik.com/guides/billing) or [billing](https://dashboard.xquik.com/en/billing).

### What are the X (Twitter) API rate limits?

Xquik enforces 3 standard X (Twitter) API rate limit windows per account.
Reads allow 500 requests per second.
Xquik changes allow 6,000 requests per 60 seconds.
Connected X (Twitter) actions allow 120 requests per 60 seconds.
Read the [X (Twitter) API rate limit guide](https://docs.xquik.com/guides/rate-limits) for 429 recovery.

## More Xquik tools

- [X (Twitter) scraper API & X (Twitter) MCP server](https://github.com/Xquik-dev/x-twitter-scraper) with REST, MCP & Skill setup.
- X (Twitter) API SDKs for [TypeScript](https://github.com/Xquik-dev/x-twitter-scraper-typescript), [Python](https://github.com/Xquik-dev/x-twitter-scraper-python), [Go](https://github.com/Xquik-dev/x-twitter-scraper-go) & [Java](https://github.com/Xquik-dev/x-twitter-scraper-java).
- X (Twitter) API SDKs for [Ruby](https://github.com/Xquik-dev/x-twitter-scraper-ruby), [Kotlin](https://github.com/Xquik-dev/x-twitter-scraper-kotlin) & [PHP](https://github.com/Xquik-dev/x-twitter-scraper-php).
- [Twitter CLI & X (Twitter) CLI](https://github.com/Xquik-dev/x-twitter-scraper-cli) for terminal workflows.
- [Twitter advanced search operators](https://github.com/Xquik-dev/x-twitter-advanced-search) with tested examples.
- X (Twitter) agent plugins for [OpenClaw](https://github.com/Xquik-dev/tweetclaw) & [Hermes Agent](https://github.com/Xquik-dev/hermes-tweet).
- X (Twitter) integrations for [n8n](https://github.com/Xquik-dev/n8n-nodes-xquik), [Prefect](https://github.com/Xquik-dev/prefect-xquik), [Haystack](https://github.com/Xquik-dev/xquik-haystack) & [Paperclip](https://github.com/Xquik-dev/paperclip-plugin-xquik).
- X (Twitter) integrations for [Terraform](https://github.com/Xquik-dev/terraform-provider-x-twitter-scraper), [Convex](https://github.com/Xquik-dev/xquik-convex), [Supabase](https://github.com/Xquik-dev/xquik-supabase) & [Strapi](https://github.com/Xquik-dev/strapi-plugin-xquik).
- X (Twitter) MCP for [AI agents](https://github.com/Xquik-dev/xquik-mcp), [VS Code](https://github.com/Xquik-dev/xquik-vscode) & [Raycast](https://github.com/Xquik-dev/xquik-raycast).
- [Xquik X API & Twitter scraper](https://xquik.com).
- [X (Twitter) API documentation](https://docs.xquik.com/api-reference/overview) and its [source](https://github.com/Xquik-dev/xquik-docs).
- [Xquik docs](https://docs.xquik.com), [Xquik llms.txt](https://xquik.com/llms.txt) & [docs llms.txt](https://docs.xquik.com/llms.txt) for AI agents.

## Semantic versioning

The package follows [SemVer](https://semver.org/spec/v2.0.0.html).
Before v1.0, minor releases may change undocumented behavior.
Review the release notes before you upgrade between minor versions.

## Project policies

Read [Contributing](CONTRIBUTING.md), [Governance](GOVERNANCE.md) & [Security](SECURITY.md).
See [OpenSSF evidence](OPENSSF.md) for verified controls and remaining blockers.
Open an [issue](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues) for questions, bugs or suggestions.

Xquik is an independent third-party service. Not affiliated with X Corp. "Twitter" and "X" are trademarks of X Corp.

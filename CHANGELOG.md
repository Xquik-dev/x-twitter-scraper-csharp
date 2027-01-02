# Changelog

## Unreleased

* Automatically generate a plain 36-character lowercase UUID v4 `Idempotency-Key` header on non-GET/HEAD/OPTIONS/TRACE requests when omitted, reused across automatic retries while preserving any caller-supplied key.

## 0.8.0 (2026-12-28)

[Compare v0.7.0...v0.8.0](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.7.0...v0.8.0).

### Breaking changes

* `TweetTranslateResponse.Translation` is now `TweetTranslation?` instead of `TweetTranslation`. X (Twitter) returns HTTP 200 with a null `translation` and an optional `message` when a post or tweet has no translation or is already in the requested language. Callers that treat nullable reference warnings as errors must handle `null` on `Translation`. Compiled callers keep linking.

### Features

* `TweetTranslateResponse` adds `Message`, a nullable `string?` property that explains why a post or tweet returned a null `Translation`. `TweetTranslateResponse.Validate()` now accepts a null `Translation` without throwing.
* `LegacyErrorCode` and `Code` add `XVideoTooLong` for the `x_video_too_long` API error code.

### Bug fixes

* Request execution now validates each final HTTP or HTTPS request URI against `ClientOptions.BaseUrl` before serializing the request body or adding credentials. The check matches scheme, case-insensitive IDN host, and effective port, rejects embedded userinfo, and throws `XTwitterScraperInvalidDataException` on failure.
* `ClientOptions.ToString()`, `HttpRequest<P>.ToString()`, `HttpResponse.ToString()`, and `XTwitterScraperApiException.Message` now omit URLs, credentials, headers, bodies, and server reason phrases. `ResponseBody` and the raw response accessors remain unchanged.

## 0.7.0 (2026-12-23)

### Breaking Changes

* `Extractions.Run` returns `ExtractionRunResponse` as a union of `ExtractionEstimateCostResponse` and `ExtractionStarted`. Read `ID`, `Status`, and `ToolType` from the started result with `TryPickStarted` or `Match`. The `ExtractionRunResponseToolType` enum has been removed.
* `AccountReauthResponse` (from `X.Accounts.Reauth`) and `AccountConnectionChallengeSubmitResponse` are union types. `CreatedAt`, `Health`, `XUserID`, and `XUsername` are no longer members on them, and their `Health` enums have been removed.
* Event types on events and webhooks use `WebhookEventType` instead of `ApiEnum<string, EventType>` across `Event.Type`, `EventDetail.Type`, `EventListParams.EventType`, and `EventTypes` on `Webhook`, `WebhookCreateParams`, `WebhookCreateResponse`, and `WebhookUpdateParams`. Assigning `EventType.TweetNew` still works, while lists typed as `List<ApiEnum<string, EventType>>` and calls to `.Value()` or `.Raw()` must be updated.
* `Instructions` on `GuestWalletCreateResponse` and `GuestWalletTopupResponse` is a required `string` instead of a `JsonElement`.
* `XLoginProxyError` has been removed from `LegacyErrorCode` and `Code`.
* `IXTwitterScraperClient` and the service interfaces include new members, so custom implementations such as test fakes must implement them.
* `ComposeCreateResponse.NextStep` is now `string?` instead of `string` because the five writing steps return no next step. Callers that treat nullable reference warnings as errors must handle `null`.
* Listed drafts now include required `UpdatedAt`. Set `UpdatedAt` when you construct a `Draft` with an initializer.

### Features

* `Webhooks.Replay` queues past events of an active signed HTTPS webhook within the last 30 days. Pass `WebhookReplayParams` with `From`, `To`, `Status` (`WebhookReplayStatus`), and optional `EventTypes`, and read `Queued` from `WebhookReplayResponse`.
* `Compose.Create` adds the `generate`, `reply`, `quote`, `humanize`, `thread`, and `hooks` writing steps, plus `Generate` and `CandidateCount` on `compose` and `refine`. `ComposeCreateResponse` adds `ComposeWritingResult`, `ComposeGenerationResult`, and 5-variant `Match` and `Switch` overloads while keeping the 3-parameter `Match` and `Switch` overloads for existing callers.
* `PaginatedTweets` adds `FailedIDs` (`failed_ids`, requested posts that failed to load, free to retry) and `UnprocessedIDs` (`unprocessed_ids`, requested posts skipped because credits ran out, free to retry after you add credits).
* `TweetListTopParams` adds `PageBudgetMs` (`X-Xquik-Page-Budget-Ms`) to limit the time for one top-tweets page.
* `EventDetail` exposes the monitored post ID, URL, author ID and username. Keyword monitors accept the 10 keyword event types. Account monitors keep their full event list.
* Email challenges expose `ChallengeID`. Failed connection attempts can include `RetryAfterMs`.
* Errors identify invalid parameters, field suggestions, missing permissions and skipped post entries. Structured errors include `Reason` and `NextStep`.
* `UserProfile` carries `WorkExperience`, the public work history X shows on a profile, as `UserWorkExperienceEntry` items. Each carries its `Title`, `CompanyName`, `EmploymentType`, `Location`, `Description`, start and end month and year, the `CompanyImage` and the linked `CompanyUser` account. A current role has no `EndMonth` or `EndYear`. A Community's `Creator` and members and a post's `TweetAuthor` carry it too.
* Every page read's response carries `NextStep`, which says how to get the next page. A last page leaves it out, so it reads `null`. That covers `PaginatedTweets`, `PaginatedUsers`, `CommunityPage`, `TweetAnalysisPage` and the other page responses, such as the list, community note, DM, job, Space and ID pages.
* `Error` carries `NextStep`, which says what to do next, and `LegacyErrorCode` and `Code` know `InvalidLanguage`, `InvalidLeague`, `InvalidGameID`, `UnsupportedLeague` and `GameNotFound`.
* `ClientOptions.DefaultTimeout` is now 80 seconds, up from 1 minute, since some API reads take longer than a minute to answer. A `Timeout` you set works as before.
* A post carries `CommunityUnavailable` when X shows no Community for it, and embedded posts carry it too. Its `Reason` is X's reason, as X writes it.
* Each `FootballScheduleGame` from `X.Sports.ListGames` carries `Rankings`, the teams X ranks in its college football poll with their `Rank`. It is empty when X ranks neither team, and for the NFL.
* `X.Users.RetrieveBatch` returns `NotFoundIDs` and `SuspendedIDs`, and `X.Users.RetrieveBatchTweets` returns those and `ProtectedIDs`. They split the unavailable IDs by X's answer. `NotFoundIDs` holds accounts that were deactivated or deleted, `SuspendedIDs` the accounts X suspended, and `ProtectedIDs` the users whose posts only approved followers see. Each reads null on an answer from before the split.
* `X.AccountConnectionLinks.List` pages through your connect links, newest first, as `AccountConnectionLinkListResponse`. Pass `NextCursor` back as `Cursor` while `HasMore` is true.
* `XAccountConnectionLink` and `AccountConnectionLinkCreateResponse` carry `ApiKeyID`, the API key that made the link, or null when a dashboard session made it. With `List`, it finds the links a leaked key made, so you can revoke them.
* `PaginatedTweets`, `PaginatedTweets2`, `PaginatedUsers` and `SportsGamePosts` carry `EndReason`, a `CoverageEndReason` present on a last page that X cut short. `Stalled` means X returned no new results 2 times in a row, so the list may hold more. Read it again later without `Cursor`.
* The 6 `X.Analysis` responses carry `UnprocessedIDs`, the IDs of the posts or texts the time ran out for. Send them again in `TweetIDs`, or those texts in `Texts`. They cost nothing.
* Every request sends `X-Xquik-SDK: csharp` beside the existing headers, so Xquik can count C# SDK requests.
* The 6 `X.Analysis` params take `Queries`, `Usernames` and `ListIDs`, which join several searches, accounts or Lists into 1 search, and `ThreadOf`, `RepliesBy`, `MediaBy` and `LikedBy`, which analyze 1 post's thread or 1 account's replies, media or likes.
* `PaginatedTweets`, `PaginatedTweets2` and `SportsGamePosts` carry `HiddenTimeline`, present on an empty last page when X shows the account's timeline to nobody, so the page doesn't mean the account posted nothing.
* Follower, following, verified follower, list member and list follower pages carry `WindowComplete`, present on the last page of an empty list whose profile counts 0 accounts in it.
* Replies diagnostics add the `ReportedHeld` stop reason, which a strategy returns once the read holds every reply X reports.
* `X.Tweets.Create` takes `MediaIDs`, the IDs that `POST /x/media` returns. Send `Media` or `MediaIDs`, not both. Error codes add `MediaNotUploaded`.
* The 6 `X.Analysis` params take `Topic` and `ImageShows`, which keep only posts about a topic or with matching photos before the analysis runs. Send one, not both. `TweetAnalysisPage` carries `TopicFilter` or `ImageFilter` with the cutoff and counts.
* `UserRetrieveMentionsParams` takes `OwnThreads`. With `Replies` set to `Exclude`, it also leaves out replies to the author's own posts.
* The 86 operations the SDK lacked gain methods. New services are `Activity`, `Monitors.Posts`, `Support.Attachments`, `X.AccountConnectionLinks`, `X.Analysis`, `X.Broadcasts`, `X.CommunityNotes`, `X.Communities.Media`, `X.Jobs`, `X.Spaces` and `X.Sports`.
* Existing models and params gain 1293 optional typed properties for fields the API already sends or reads.
* `POST /x/accounts/bulk-retry` can name accounts through `AccountIDs`. Leaving it unset still retries every account.
* `X.Accounts.Create` and `X.Accounts.Reauth` take `ConnectionAttemptID`, and `AccountReauthResponse` gains the fields of a sign-in that is still pending.
* Extraction tool types gain `UserAffiliates`.
* `TweetSearchParams`, `UserRetrieveTweetsParams`, `UserRetrieveRepliesParams` and `UserRetrieveMediaParams` take `Topic` and `ImageShows`. `ExtractionRunParams` and `ExtractionEstimateCostParams` take both, and `MediaDownloadParams` takes `ImageShows`.
* A filtered `PaginatedTweets` carries `TopicFilter` or `ImageFilter`, and each kept post carries `TopicScore` or `ImageScore`. `ExtractionJob` carries both summaries, and `MediaDownloadResponse` carries `ImageFilter`.
* `EventType` gains `TweetDeleted`, `BroadcastStarted`, `SpaceStarted`, `FollowingAdded`, `FollowingRemoved`, `FollowerAdded`, `FollowerRemoved`, `ProfileFollowersChanged` and `ProfileFollowingChanged`.
* `MonitorType` and `EventDetailMonitorType` gain `Post`.
* `Locale` gains `Ja`, `Ko` and `Zh`.
* The replies `Mode` gains `Standard`.
* `XAccount` and `XAccountDetail` gain `ConnectedAt`. It replaces an older timestamp property, which stays and is now marked obsolete.

### Bug Fixes

* `GuestWalletRetrieveStatusParams` and `GuestWalletTopupParams` now send `BearerToken` (`OAuthBearer`) in addition to `ApiKey` so guest keys work through `Authorization: Bearer`.
* Path parameters are percent-encoded, and values that are null, empty, only whitespace, `.`, `..`, or contain control characters throw `XTwitterScraperInvalidDataException` before a request is sent. Pass plain unencoded IDs rather than percent-encoding them before calling the client.
* Response validation accepts the compose score result. `TotalChecks` is 1 and each engagement `Multiplier` is `Source default. Production value can vary.`, as the API returns them.

### Documentation

* `ExtractionRetrieveParams.Limit` XML documentation now states that a result page holds up to 10,000 results instead of 1,000.
* The README title is now "X API & Twitter API C# SDK by Xquik".
* The README says near the top what Xquik is, how it bills and that it is not affiliated with X Corp.
* The NuGet description and tags lead with X API & Twitter API, and the package has the Xquik icon.
* Doc comments use the current price. An active monitor costs 30 credits per hour.

### Dependencies

* System.Text.Json moves from 10.0.11 to 10.0.16.
* On .NET Standard 2.0, System.Collections.Immutable moves from 10.0.11 to 10.0.12.

## 0.6.2 (2026-08-21)

Full Changelog: [v0.6.1...v0.6.2](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.6.1...v0.6.2)

### Documentation

* Remove repeated setup instructions and repair release links.

## 0.6.1 (2026-08-21)

Full Changelog: [v0.6.0...v0.6.1](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.6.0...v0.6.1)

### Documentation

* tighten SDK guidance and examples

### Bug Fixes

* replace file exports instead of leaving stale trailing data

## 0.6.0 (2026-07-29)

Full Changelog: [v0.5.4...v0.6.0](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.5.4...v0.6.0)

### Features

* **api:** api update ([3bae29a](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/3bae29a81a3e52f8b943cb9b0e15b168fdd7f609))
* **api:** api update ([52fc432](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/52fc432ac86866625f6ce062c8429df748841472))
* **api:** add complete reply extraction and isolate reply diagnostics from generic pagination ([#29](https://github.com/Xquik-dev/x-twitter-scraper-csharp/pull/29)) ([acaada7](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/acaada7cca1a4faeb281c7a5385c5921fa549a7c))


### Bug Fixes

* **client:** tolerate JSON null in required untyped fields and prefer more specific union variants ([a2832e9](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/a2832e90f2bc35a792afb1159c54186e6e1e65c2))
* make draft release validation least-privilege
* make draft release lookup reliable ([#25](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues/25)) ([559ec94](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/559ec945b4d5d1692425ea1df0f3f5ed9a0aa39c))
* publish assets before immutable release ([#23](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues/23)) ([b88673f](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/b88673fcc9c55166bd9ac690ddea783d4c0e34a5))


### Chores

* add FUNDING.yml pointing to xquik.com ([5f1718a](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/5f1718af025353251ea14372bb2f1785e00722a3))
* add per-file license evidence ([816cf24](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/816cf24a302e25e9b7164170d519c4ddd87bd541))
* enforce OpenSSF Gold technical controls ([030b107](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/030b10779d2fa7e5c36ed401c71780753aeb9ad0))
* improve C# package metadata ([84fb3c6](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/84fb3c6500f1ca7561aa38384508f0892c903a5e))
* **internal:** version bump ([7c5b952](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/7c5b952ff8488ec051a38c99e58dc602e9593262))
* normalize C# line endings ([#14](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues/14)) ([3f11392](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/3f11392f250f60c130b739ae592dafac92c31765))
* point NuGet metadata to C# docs ([124ceee](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/124ceee00ca0dfbd9ed9ab7be9d2f0ad18cb9682))
* prepare v0.4.5 ([36330b9](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/36330b96c778bdb16d38aafa8c0af0eacd57253d))


### Documentation

* add Contributor Covenant 2.1 Code of Conduct ([a62e004](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/a62e00409b02a14bc3c518aa609d6ece6f1c15ec))
* add DeepWiki badge ([6b93e3f](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/6b93e3f013de6fb5c11d36d7fbbf0a32d01829e2))
* clarify repository discovery ([e4a8544](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/e4a8544e19585b17a2f7a024e2cab21fd0641103))
* map common X data tasks ([#17](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues/17)) ([71b727c](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/71b727cdfa43bbadda0269120c396ea0272050f2))

## 0.5.5 (2026-07-24)

### Bug Fixes

* publish assets before immutable release ([#23](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues/23)) ([b88673f](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/b88673fcc9c55166bd9ac690ddea783d4c0e34a5))

## 0.5.4 (2026-07-24)

Full Changelog: [v0.5.3...v0.5.4](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.5.3...v0.5.4)

### Chores

* add per-file license evidence ([816cf24](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/816cf24a302e25e9b7164170d519c4ddd87bd541))
* enforce OpenSSF Gold technical controls ([030b107](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/030b10779d2fa7e5c36ed401c71780753aeb9ad0))


### Documentation

* clarify repository discovery ([e4a8544](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/e4a8544e19585b17a2f7a024e2cab21fd0641103))

## 0.5.3 (2026-07-23)

Full Changelog: [v0.5.2...v0.5.3](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.5.2...v0.5.3)

### Documentation

* map common X data tasks ([#17](https://github.com/Xquik-dev/x-twitter-scraper-csharp/issues/17)) ([71b727c](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/71b727cdfa43bbadda0269120c396ea0272050f2))

## 0.5.2 (2026-07-23)

Full Changelog: [v0.5.1...v0.5.2](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.5.1...v0.5.2)

### Chores

* sync released C# SDK ([090f22d](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/090f22df8463334b7ec0c1413225f8782d12aac9))

## 0.5.1 (2026-07-22)

Full Changelog: [v0.5.0...v0.5.1](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.5.0...v0.5.1)

### Fixes

* Adds typed Compose, Refine, and Score request variants.
* Explains why `hasMedia` is ignored.
* Handles null-only scorer weights safely.

## 0.5.0 (2026-07-22)

Full Changelog: [v0.4.5...v0.5.0](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.4.5...v0.5.0)

### Features

* **api:** propagate durable write actions ([e46f68c](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/e46f68cb1871e28aff9048612a0c68d3706cdb13))
* **api:** propagate production write-action contract ([129c565](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/129c565aa4cebc2096e67d69b66b56cabeddb965))


### Bug Fixes

* restore valid SDK CI workflow ([842b80b](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/842b80b227b044bcf6a2c134552133a2364a45d4))

## 0.4.4 (2026-07-14)

Full Changelog: [v0.4.3...v0.4.4](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.4.3...v0.4.4)

### Features

* regenerate the SDK from the finalized API contract
* add guest wallets, credit top-ups, keyword monitors, webhook resume, account challenges, and write-action status
* refresh current read and write request and response types

### Security

* retain OIDC trusted publishing and immutable GitHub Actions pins

## 0.4.3 (2026-07-13)

Full Changelog: [v0.4.2...v0.4.3](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.4.2...v0.4.3)

### Chores

* publish accurate Xquik package metadata and non-affiliation copy
* update stable build and test dependencies

### Continuous Integration

* replace the long-lived NuGet key with trusted publishing
* pin and harden GitHub Actions workflows

## 0.4.2 (2026-04-25)

Full Changelog: [v0.4.1...v0.4.2](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.4.1...v0.4.2)

### Documentation

* add Contributor Covenant 2.1 Code of Conduct ([a62e004](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/a62e00409b02a14bc3c518aa609d6ece6f1c15ec))

## 0.4.1 (2026-04-22)

Full Changelog: [v0.4.0...v0.4.1](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.4.0...v0.4.1)

### Bug Fixes

* escape ampersand in OpenAPI summaries for C# XML docs ([db25273](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/db25273389ef55215ca88f8828ac62a63ef92b7d))

## 0.4.0 (2026-04-22)

Full Changelog: [v0.3.0...v0.4.0](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.3.0...v0.4.0)

### Features

* **api:** api update ([739e7ff](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/739e7ff053b9f231bd7f4a76803a2631439d3947))
* **api:** api update ([8d82368](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/8d823689cec9b413e618c9bfdc5a7d4b837b21b4))
* **api:** api update ([3a5a9e7](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/3a5a9e7d951ad61707709a91bffee20594eb58e9))
* **api:** api update ([5000bc9](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/5000bc965aa7184aaabaeec001679bd7b37f5b88))


### Bug Fixes

* **tests:** round-trip urls correctly ([1773360](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/1773360afd7751305c2fbad2350919bcc2e14e5e))


### Chores

* sync OpenAPI spec ([9ad82a2](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/9ad82a28788a0fa5853bc28666c04d8bf35220b9))
* wire production_repo for all targets ([3eb0d89](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/3eb0d897f16b37a69272cd99292c95243c27515b))

## 0.3.0 (2026-04-08)

Full Changelog: [v0.2.0...v0.3.0](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.2.0...v0.3.0)

### Features

* **api:** api update ([4b57dda](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/4b57dda5deed7a8f529f35ca701a6d8def223db9))
* **api:** api update ([4579c6f](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/4579c6f393788ffb35297d33d3390bdf29dcd557))
* **api:** api update ([e6d6ad8](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/e6d6ad8bd2b7b54bc9cd6cf8b99cf35f3b4ef436))
* **api:** api update ([aa6de12](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/aa6de123de4aa69f3aec8767875c196952f0c8ea))
* **api:** api update ([ca7b861](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/ca7b861b08a4746fabf69896051df37b014a8c0e))
* **api:** api update ([902c35c](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/902c35cdde409c616f97466abb232414b7733333))
* **api:** api update ([08d35d1](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/08d35d12205c4bae6c0bb04ebae61d0523fb7879))
* **api:** api update ([5c7f059](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/5c7f0591f585d60618bb527d4f6b19ad26a3635e))


### Chores

* update SDK settings ([d10d8fd](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/d10d8fda09de4b204b5eb3b9d2c90f5483bef143))

## 0.2.0 (2026-04-01)

Full Changelog: [v0.1.0...v0.2.0](https://github.com/Xquik-dev/x-twitter-scraper-csharp/compare/v0.1.0...v0.2.0)

### Features

* **api:** api update ([67820cf](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/67820cfbf09daac536f87af536ad6bda5f35d133))
* **api:** api update ([0ef4a28](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/0ef4a28ab6ce9d1684413d3c06a8cfe3c23ca272))
* **client:** enable gzip decompression ([47b1817](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/47b1817600d9f8bdecad3d16cd02b775983a392b))


### Bug Fixes

* **client:** allow cancelling when enumerating over an http response ([fb1bcd7](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/fb1bcd7ec15f7522cca9bb3b05e19568d2348ac6))


### Chores

* update SDK settings ([1074d24](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/1074d240f036895599c2838dd2c6880cf23f2820))

## 0.1.0 (2026-03-30)

### Features

* **api:** api update ([3bae29a](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/3bae29a81a3e52f8b943cb9b0e15b168fdd7f609))
* **api:** api update ([52fc432](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/52fc432ac86866625f6ce062c8429df748841472))


### Chores

* update SDK settings ([3f4accb](https://github.com/Xquik-dev/x-twitter-scraper-csharp/commit/3f4accb938ed18da9933c2d3f9f158634e0e36fa))

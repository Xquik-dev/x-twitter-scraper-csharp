// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models;

namespace XTwitterScraper.Tests.Models;

public class ErrorTest : TestBase
{
    [Theory]
    [InlineData(0, "InternalError")]
    [InlineData(1, "AccountAlreadyConnected")]
    [InlineData(2, "XAccountConnectPermissionRequired")]
    [InlineData(3, "XAccountMismatch")]
    [InlineData(4, "AccountNeedsReauth")]
    [InlineData(5, "AccountNotFound")]
    [InlineData(6, "AccountRequired")]
    [InlineData(7, "AccountRestricted")]
    [InlineData(8, "ApiKeyExpired")]
    [InlineData(9, "ApiKeyLimitReached")]
    [InlineData(10, "ApiKeyPaused")]
    [InlineData(11, "ApiKeyBudgetReached")]
    [InlineData(12, "ApiKeyRevoked")]
    [InlineData(13, "IpNotAllowed")]
    [InlineData(14, "ArticleNotFound")]
    [InlineData(15, "Closed")]
    [InlineData(16, "DmNotPermitted")]
    [InlineData(17, "InvalidFormat")]
    [InlineData(18, "InvalidID")]
    [InlineData(19, "InvalidInput")]
    [InlineData(20, "InvalidMediaUrl")]
    [InlineData(21, "InvalidMessageId")]
    [InlineData(22, "InvalidParams")]
    [InlineData(23, "InvalidToolType")]
    [InlineData(24, "InvalidTweetID")]
    [InlineData(25, "InvalidTweetUrl")]
    [InlineData(26, "InvalidUserID")]
    [InlineData(27, "InvalidUserIds")]
    [InlineData(28, "InvalidUsername")]
    [InlineData(29, "InvalidJson")]
    [InlineData(30, "InvalidLanguage")]
    [InlineData(31, "InvalidLeague")]
    [InlineData(32, "InvalidGameID")]
    [InlineData(33, "UnsupportedLeague")]
    [InlineData(34, "GameNotFound")]
    [InlineData(35, "InsufficientCredits")]
    [InlineData(36, "InsufficientScope")]
    [InlineData(37, "JobNotFound")]
    [InlineData(38, "LoginCooldown")]
    [InlineData(39, "LoginFailed")]
    [InlineData(40, "MediaDownloadFailed")]
    [InlineData(41, "MediaNotUploaded")]
    [InlineData(42, "MediaTooLarge")]
    [InlineData(43, "MediaUnavailable")]
    [InlineData(44, "MissingParams")]
    [InlineData(45, "MissingQuery")]
    [InlineData(46, "MonitorAlreadyExists")]
    [InlineData(47, "MonitorProfileUnavailable")]
    [InlineData(48, "NoMedia")]
    [InlineData(49, "NoCredits")]
    [InlineData(50, "NoSubscription")]
    [InlineData(51, "ExtractionTerminal")]
    [InlineData(52, "NotFound")]
    [InlineData(53, "PaymentFailed")]
    [InlineData(54, "PostUnavailable")]
    [InlineData(55, "PriceChanged")]
    [InlineData(56, "RateLimitExceeded")]
    [InlineData(57, "ServiceUnavailable")]
    [InlineData(58, "SessionRequired")]
    [InlineData(59, "StyleNotFound")]
    [InlineData(60, "SubscriptionInactive")]
    [InlineData(61, "TweetNotFound")]
    [InlineData(62, "Unauthenticated")]
    [InlineData(63, "UnsupportedField")]
    [InlineData(64, "UserNotFound")]
    [InlineData(65, "BodyTooLarge")]
    [InlineData(66, "BookmarkFoldersUnavailable")]
    [InlineData(67, "BroadcastNotFound")]
    [InlineData(68, "CheckoutUnavailable")]
    [InlineData(69, "ConnectionChallengeExpired")]
    [InlineData(70, "ConnectionChallengeInactive")]
    [InlineData(71, "ContributorNotFound")]
    [InlineData(72, "CoverageCursorGone")]
    [InlineData(73, "CoverageCursorUnavailable")]
    [InlineData(74, "CursorAccountUnavailable")]
    [InlineData(75, "DraftNotFound")]
    [InlineData(76, "DrawTooLarge")]
    [InlineData(77, "Expired")]
    [InlineData(78, "FavoritersUnavailable")]
    [InlineData(79, "Forbidden")]
    [InlineData(80, "GuestWalletUnavailable")]
    [InlineData(81, "GuestWalletsDisabled")]
    [InlineData(82, "GuestWalletsUnavailable")]
    [InlineData(83, "IdempotencyConflict")]
    [InlineData(84, "IdempotencyInProgress")]
    [InlineData(85, "IdempotencyKeyConflict")]
    [InlineData(86, "InvalidBroadcastId")]
    [InlineData(87, "InvalidCommunityID")]
    [InlineData(88, "InvalidCommunityTopic")]
    [InlineData(89, "InvalidCompleteRepliesRequest")]
    [InlineData(90, "InvalidContributorAlias")]
    [InlineData(91, "InvalidCoverageCursor")]
    [InlineData(92, "InvalidCoverageRequest")]
    [InlineData(93, "InvalidCursor")]
    [InlineData(94, "InvalidIdempotencyKey")]
    [InlineData(95, "InvalidJobFilter")]
    [InlineData(96, "InvalidJobId")]
    [InlineData(97, "InvalidListID")]
    [InlineData(98, "InvalidNewsId")]
    [InlineData(99, "InvalidOutputOptions")]
    [InlineData(100, "InvalidPaymentAmount")]
    [InlineData(101, "InvalidRange")]
    [InlineData(102, "InvalidReplyOptions")]
    [InlineData(103, "InvalidSpaceId")]
    [InlineData(104, "LikesUnavailable")]
    [InlineData(105, "ListNotFound")]
    [InlineData(106, "LoginRateLimited")]
    [InlineData(107, "LoginServiceUnavailable")]
    [InlineData(108, "MissingIdempotencyKey")]
    [InlineData(109, "MissingIds")]
    [InlineData(110, "MissingUrl")]
    [InlineData(111, "NewsNotFound")]
    [InlineData(112, "NoCachedStyle")]
    [InlineData(113, "PaginationStalled")]
    [InlineData(114, "PasskeyRequired")]
    [InlineData(115, "RateLimited")]
    [InlineData(116, "ReadRequestTimeout")]
    [InlineData(117, "ReplayUnavailable")]
    [InlineData(118, "RepliesIncomplete")]
    [InlineData(119, "RetweetersIncomplete")]
    [InlineData(120, "SearchUnavailable")]
    [InlineData(121, "SpaceCanceled")]
    [InlineData(122, "SpaceNotEnded")]
    [InlineData(123, "SupportMediaRateLimit")]
    [InlineData(124, "SupportRequestRateLimit")]
    [InlineData(125, "TelegramUnavailable")]
    [InlineData(126, "TooManyStreams")]
    [InlineData(127, "TopupInProgress")]
    [InlineData(128, "UnknownField")]
    [InlineData(129, "UnsupportedMediaCombination")]
    [InlineData(130, "UnsupportedMediaType")]
    [InlineData(131, "WebhookInactive")]
    [InlineData(132, "WriteTrackingUnavailable")]
    [InlineData(133, "XWriteUnconfirmed")]
    [InlineData(134, "XAccountFeatureRequired")]
    [InlineData(135, "XAccountProtected")]
    [InlineData(136, "XAccountSuspended")]
    [InlineData(137, "XApiRateLimited")]
    [InlineData(138, "XApiUnavailable")]
    [InlineData(139, "XApiUnauthorized")]
    [InlineData(140, "XAuthFailure")]
    [InlineData(141, "XAutomationRefused")]
    [InlineData(142, "XCommunityCreationClosed")]
    [InlineData(143, "XCommunityNotJoined")]
    [InlineData(144, "XCommunityNotSelectable")]
    [InlineData(145, "XCommunityPostPublic")]
    [InlineData(146, "XCommunityPostRemoved")]
    [InlineData(147, "XContentTooLong")]
    [InlineData(148, "XDailyLimit")]
    [InlineData(149, "XDmNotAllowed")]
    [InlineData(150, "XDmNotDeleted")]
    [InlineData(151, "XDmNotSent")]
    [InlineData(152, "XDuplicateAction")]
    [InlineData(153, "XLoginAuthFailed")]
    [InlineData(154, "XLoginChallenge")]
    [InlineData(155, "XLoginDenied")]
    [InlineData(156, "XLoginFailed")]
    [InlineData(157, "XLoginRateLimited")]
    [InlineData(158, "XLoginServiceUnavailable")]
    [InlineData(159, "XLoginSuspended")]
    [InlineData(160, "XImageInvalid")]
    [InlineData(161, "XMediaRejected")]
    [InlineData(162, "XPostNotSent")]
    [InlineData(163, "XRateLimited")]
    [InlineData(164, "XRejected")]
    [InlineData(165, "XReplyNotAllowed")]
    [InlineData(166, "XReplyTargetUnavailable")]
    [InlineData(167, "XTargetNotFound")]
    [InlineData(168, "XTransientError")]
    [InlineData(169, "XUserLookupFailed")]
    [InlineData(170, "XVideoTooLarge")]
    [InlineData(171, "XWriteAmbiguous")]
    [InlineData(172, "XWriteFailed")]
    [InlineData(173, "TooManyIds")]
    [InlineData(174, "UnsupportedCursorParameter")]
    [InlineData(175, "XUsernameTaken")]
    public void ErrorCodes_KeepVersion070Ordinals(int ordinal, string name)
    {
        Assert.Equal(name, System.Enum.GetName(typeof(LegacyErrorCode), ordinal));
        Assert.Equal(name, System.Enum.GetName(typeof(Code), ordinal));
    }

    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Reason = "temporary_issue",
            RetryAfter = 60,
            RetryAfterMs = 60000,
        };

        ErrorError expectedErrorValue = LegacyErrorCode.InvalidInput;
        string expectedMessage = "Invalid input. Check the request body.";
        string expectedReason = "temporary_issue";
        long expectedRetryAfter = 60;
        long expectedRetryAfterMs = 60000;

        Assert.Equal(expectedErrorValue, model.ErrorValue);
        Assert.Equal(expectedMessage, model.Message);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedRetryAfter, model.RetryAfter);
        Assert.Equal(expectedRetryAfterMs, model.RetryAfterMs);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Reason = "temporary_issue",
            RetryAfter = 60,
            RetryAfterMs = 60000,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Reason = "temporary_issue",
            RetryAfter = 60,
            RetryAfterMs = 60000,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Error>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ErrorError expectedErrorValue = LegacyErrorCode.InvalidInput;
        string expectedMessage = "Invalid input. Check the request body.";
        string expectedReason = "temporary_issue";
        long expectedRetryAfter = 60;
        long expectedRetryAfterMs = 60000;

        Assert.Equal(expectedErrorValue, deserialized.ErrorValue);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedRetryAfter, deserialized.RetryAfter);
        Assert.Equal(expectedRetryAfterMs, deserialized.RetryAfterMs);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Reason = "temporary_issue",
            RetryAfter = 60,
            RetryAfterMs = 60000,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Error { ErrorValue = LegacyErrorCode.InvalidInput };

        Assert.Null(model.Message);
        Assert.False(model.RawData.ContainsKey("message"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.RetryAfter);
        Assert.False(model.RawData.ContainsKey("retryAfter"));
        Assert.Null(model.RetryAfterMs);
        Assert.False(model.RawData.ContainsKey("retryAfterMs"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Error { ErrorValue = LegacyErrorCode.InvalidInput };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,

            Message = null,
            Reason = null,
            RetryAfter = null,
            RetryAfterMs = null,
        };

        Assert.Null(model.Message);
        Assert.False(model.RawData.ContainsKey("message"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.RetryAfter);
        Assert.False(model.RawData.ContainsKey("retryAfter"));
        Assert.Null(model.RetryAfterMs);
        Assert.False(model.RawData.ContainsKey("retryAfterMs"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,

            Message = null,
            Reason = null,
            RetryAfter = null,
            RetryAfterMs = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Error
        {
            ErrorValue = LegacyErrorCode.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Reason = "temporary_issue",
            RetryAfter = 60,
            RetryAfterMs = 60000,
        };

        Error copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ErrorErrorTest : TestBase
{
    [Fact]
    public void LegacyErrorCodeValidationWorks()
    {
        ErrorError value = LegacyErrorCode.InvalidInput;
        value.Validate();
    }

    [Fact]
    public void StructuredValidationWorks()
    {
        ErrorError value = new StructuredError()
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };
        value.Validate();
    }

    [Fact]
    public void LegacyErrorCodeSerializationRoundtripWorks()
    {
        ErrorError value = LegacyErrorCode.InvalidInput;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorError>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void StructuredSerializationRoundtripWorks()
    {
        ErrorError value = new StructuredError()
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ErrorError>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LegacyErrorCodeTest : TestBase
{
    [Theory]
    [InlineData(LegacyErrorCode.InternalError)]
    [InlineData(LegacyErrorCode.AccountAlreadyConnected)]
    [InlineData(LegacyErrorCode.AccountNeedsReauth)]
    [InlineData(LegacyErrorCode.AccountNotFound)]
    [InlineData(LegacyErrorCode.AccountRequired)]
    [InlineData(LegacyErrorCode.AccountRestricted)]
    [InlineData(LegacyErrorCode.ApiKeyLimitReached)]
    [InlineData(LegacyErrorCode.ArticleNotFound)]
    [InlineData(LegacyErrorCode.DmNotPermitted)]
    [InlineData(LegacyErrorCode.InvalidFormat)]
    [InlineData(LegacyErrorCode.InvalidID)]
    [InlineData(LegacyErrorCode.InvalidInput)]
    [InlineData(LegacyErrorCode.InvalidParams)]
    [InlineData(LegacyErrorCode.InvalidToolType)]
    [InlineData(LegacyErrorCode.InvalidTweetID)]
    [InlineData(LegacyErrorCode.InvalidTweetUrl)]
    [InlineData(LegacyErrorCode.InvalidUserID)]
    [InlineData(LegacyErrorCode.InvalidUserIds)]
    [InlineData(LegacyErrorCode.InvalidUsername)]
    [InlineData(LegacyErrorCode.InvalidJson)]
    [InlineData(LegacyErrorCode.InsufficientCredits)]
    [InlineData(LegacyErrorCode.LoginCooldown)]
    [InlineData(LegacyErrorCode.LoginFailed)]
    [InlineData(LegacyErrorCode.MediaDownloadFailed)]
    [InlineData(LegacyErrorCode.MissingParams)]
    [InlineData(LegacyErrorCode.MissingQuery)]
    [InlineData(LegacyErrorCode.MonitorAlreadyExists)]
    [InlineData(LegacyErrorCode.NoMedia)]
    [InlineData(LegacyErrorCode.NoCredits)]
    [InlineData(LegacyErrorCode.NoSubscription)]
    [InlineData(LegacyErrorCode.NotFound)]
    [InlineData(LegacyErrorCode.PaymentFailed)]
    [InlineData(LegacyErrorCode.RateLimitExceeded)]
    [InlineData(LegacyErrorCode.ServiceUnavailable)]
    [InlineData(LegacyErrorCode.StyleNotFound)]
    [InlineData(LegacyErrorCode.SubscriptionInactive)]
    [InlineData(LegacyErrorCode.TweetNotFound)]
    [InlineData(LegacyErrorCode.Unauthenticated)]
    [InlineData(LegacyErrorCode.UnsupportedField)]
    [InlineData(LegacyErrorCode.UserNotFound)]
    [InlineData(LegacyErrorCode.BodyTooLarge)]
    [InlineData(LegacyErrorCode.CheckoutUnavailable)]
    [InlineData(LegacyErrorCode.ConnectionChallengeExpired)]
    [InlineData(LegacyErrorCode.ConnectionChallengeInactive)]
    [InlineData(LegacyErrorCode.DraftNotFound)]
    [InlineData(LegacyErrorCode.FavoritersUnavailable)]
    [InlineData(LegacyErrorCode.Forbidden)]
    [InlineData(LegacyErrorCode.GuestWalletUnavailable)]
    [InlineData(LegacyErrorCode.GuestWalletsDisabled)]
    [InlineData(LegacyErrorCode.GuestWalletsUnavailable)]
    [InlineData(LegacyErrorCode.IdempotencyConflict)]
    [InlineData(LegacyErrorCode.IdempotencyKeyConflict)]
    [InlineData(LegacyErrorCode.InvalidCommunityID)]
    [InlineData(LegacyErrorCode.InvalidIdempotencyKey)]
    [InlineData(LegacyErrorCode.InvalidListID)]
    [InlineData(LegacyErrorCode.InvalidPaymentAmount)]
    [InlineData(LegacyErrorCode.InvalidRange)]
    [InlineData(LegacyErrorCode.LoginRateLimited)]
    [InlineData(LegacyErrorCode.MissingIdempotencyKey)]
    [InlineData(LegacyErrorCode.MissingIds)]
    [InlineData(LegacyErrorCode.NoCachedStyle)]
    [InlineData(LegacyErrorCode.PasskeyRequired)]
    [InlineData(LegacyErrorCode.RateLimited)]
    [InlineData(LegacyErrorCode.ReadRequestTimeout)]
    [InlineData(LegacyErrorCode.RepliesIncomplete)]
    [InlineData(LegacyErrorCode.SupportMediaRateLimit)]
    [InlineData(LegacyErrorCode.SupportRequestRateLimit)]
    [InlineData(LegacyErrorCode.TooManyIds)]
    [InlineData(LegacyErrorCode.UnknownField)]
    [InlineData(LegacyErrorCode.UnsupportedMediaType)]
    [InlineData(LegacyErrorCode.WebhookInactive)]
    [InlineData(LegacyErrorCode.WriteTrackingUnavailable)]
    [InlineData(LegacyErrorCode.XWriteUnconfirmed)]
    [InlineData(LegacyErrorCode.XAccountFeatureRequired)]
    [InlineData(LegacyErrorCode.XAccountProtected)]
    [InlineData(LegacyErrorCode.XAccountSuspended)]
    [InlineData(LegacyErrorCode.XApiRateLimited)]
    [InlineData(LegacyErrorCode.XApiUnavailable)]
    [InlineData(LegacyErrorCode.XApiUnauthorized)]
    [InlineData(LegacyErrorCode.XAuthFailure)]
    [InlineData(LegacyErrorCode.XContentTooLong)]
    [InlineData(LegacyErrorCode.XDailyLimit)]
    [InlineData(LegacyErrorCode.XDmNotAllowed)]
    [InlineData(LegacyErrorCode.XDuplicateAction)]
    [InlineData(LegacyErrorCode.XLoginAuthFailed)]
    [InlineData(LegacyErrorCode.XLoginChallenge)]
    [InlineData(LegacyErrorCode.XLoginDenied)]
    [InlineData(LegacyErrorCode.XLoginFailed)]
    [InlineData(LegacyErrorCode.XLoginRateLimited)]
    [InlineData(LegacyErrorCode.XLoginServiceUnavailable)]
    [InlineData(LegacyErrorCode.XLoginSuspended)]
    [InlineData(LegacyErrorCode.XRateLimited)]
    [InlineData(LegacyErrorCode.XRejected)]
    [InlineData(LegacyErrorCode.XTargetNotFound)]
    [InlineData(LegacyErrorCode.XTransientError)]
    [InlineData(LegacyErrorCode.XUserLookupFailed)]
    [InlineData(LegacyErrorCode.XWriteAmbiguous)]
    [InlineData(LegacyErrorCode.XWriteFailed)]
    public void Validation_Works(LegacyErrorCode rawValue)
    {
        ApiEnum<string, LegacyErrorCode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, LegacyErrorCode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<XTwitterScraperInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(LegacyErrorCode.InternalError)]
    [InlineData(LegacyErrorCode.AccountAlreadyConnected)]
    [InlineData(LegacyErrorCode.AccountNeedsReauth)]
    [InlineData(LegacyErrorCode.AccountNotFound)]
    [InlineData(LegacyErrorCode.AccountRequired)]
    [InlineData(LegacyErrorCode.AccountRestricted)]
    [InlineData(LegacyErrorCode.ApiKeyLimitReached)]
    [InlineData(LegacyErrorCode.ArticleNotFound)]
    [InlineData(LegacyErrorCode.DmNotPermitted)]
    [InlineData(LegacyErrorCode.InvalidFormat)]
    [InlineData(LegacyErrorCode.InvalidID)]
    [InlineData(LegacyErrorCode.InvalidInput)]
    [InlineData(LegacyErrorCode.InvalidParams)]
    [InlineData(LegacyErrorCode.InvalidToolType)]
    [InlineData(LegacyErrorCode.InvalidTweetID)]
    [InlineData(LegacyErrorCode.InvalidTweetUrl)]
    [InlineData(LegacyErrorCode.InvalidUserID)]
    [InlineData(LegacyErrorCode.InvalidUserIds)]
    [InlineData(LegacyErrorCode.InvalidUsername)]
    [InlineData(LegacyErrorCode.InvalidJson)]
    [InlineData(LegacyErrorCode.InsufficientCredits)]
    [InlineData(LegacyErrorCode.LoginCooldown)]
    [InlineData(LegacyErrorCode.LoginFailed)]
    [InlineData(LegacyErrorCode.MediaDownloadFailed)]
    [InlineData(LegacyErrorCode.MissingParams)]
    [InlineData(LegacyErrorCode.MissingQuery)]
    [InlineData(LegacyErrorCode.MonitorAlreadyExists)]
    [InlineData(LegacyErrorCode.NoMedia)]
    [InlineData(LegacyErrorCode.NoCredits)]
    [InlineData(LegacyErrorCode.NoSubscription)]
    [InlineData(LegacyErrorCode.NotFound)]
    [InlineData(LegacyErrorCode.PaymentFailed)]
    [InlineData(LegacyErrorCode.RateLimitExceeded)]
    [InlineData(LegacyErrorCode.ServiceUnavailable)]
    [InlineData(LegacyErrorCode.StyleNotFound)]
    [InlineData(LegacyErrorCode.SubscriptionInactive)]
    [InlineData(LegacyErrorCode.TweetNotFound)]
    [InlineData(LegacyErrorCode.Unauthenticated)]
    [InlineData(LegacyErrorCode.UnsupportedField)]
    [InlineData(LegacyErrorCode.UserNotFound)]
    [InlineData(LegacyErrorCode.BodyTooLarge)]
    [InlineData(LegacyErrorCode.CheckoutUnavailable)]
    [InlineData(LegacyErrorCode.ConnectionChallengeExpired)]
    [InlineData(LegacyErrorCode.ConnectionChallengeInactive)]
    [InlineData(LegacyErrorCode.DraftNotFound)]
    [InlineData(LegacyErrorCode.FavoritersUnavailable)]
    [InlineData(LegacyErrorCode.Forbidden)]
    [InlineData(LegacyErrorCode.GuestWalletUnavailable)]
    [InlineData(LegacyErrorCode.GuestWalletsDisabled)]
    [InlineData(LegacyErrorCode.GuestWalletsUnavailable)]
    [InlineData(LegacyErrorCode.IdempotencyConflict)]
    [InlineData(LegacyErrorCode.IdempotencyKeyConflict)]
    [InlineData(LegacyErrorCode.InvalidCommunityID)]
    [InlineData(LegacyErrorCode.InvalidIdempotencyKey)]
    [InlineData(LegacyErrorCode.InvalidListID)]
    [InlineData(LegacyErrorCode.InvalidPaymentAmount)]
    [InlineData(LegacyErrorCode.InvalidRange)]
    [InlineData(LegacyErrorCode.LoginRateLimited)]
    [InlineData(LegacyErrorCode.MissingIdempotencyKey)]
    [InlineData(LegacyErrorCode.MissingIds)]
    [InlineData(LegacyErrorCode.NoCachedStyle)]
    [InlineData(LegacyErrorCode.PasskeyRequired)]
    [InlineData(LegacyErrorCode.RateLimited)]
    [InlineData(LegacyErrorCode.ReadRequestTimeout)]
    [InlineData(LegacyErrorCode.RepliesIncomplete)]
    [InlineData(LegacyErrorCode.SupportMediaRateLimit)]
    [InlineData(LegacyErrorCode.SupportRequestRateLimit)]
    [InlineData(LegacyErrorCode.TooManyIds)]
    [InlineData(LegacyErrorCode.UnknownField)]
    [InlineData(LegacyErrorCode.UnsupportedMediaType)]
    [InlineData(LegacyErrorCode.WebhookInactive)]
    [InlineData(LegacyErrorCode.WriteTrackingUnavailable)]
    [InlineData(LegacyErrorCode.XWriteUnconfirmed)]
    [InlineData(LegacyErrorCode.XAccountFeatureRequired)]
    [InlineData(LegacyErrorCode.XAccountProtected)]
    [InlineData(LegacyErrorCode.XAccountSuspended)]
    [InlineData(LegacyErrorCode.XApiRateLimited)]
    [InlineData(LegacyErrorCode.XApiUnavailable)]
    [InlineData(LegacyErrorCode.XApiUnauthorized)]
    [InlineData(LegacyErrorCode.XAuthFailure)]
    [InlineData(LegacyErrorCode.XContentTooLong)]
    [InlineData(LegacyErrorCode.XDailyLimit)]
    [InlineData(LegacyErrorCode.XDmNotAllowed)]
    [InlineData(LegacyErrorCode.XDuplicateAction)]
    [InlineData(LegacyErrorCode.XLoginAuthFailed)]
    [InlineData(LegacyErrorCode.XLoginChallenge)]
    [InlineData(LegacyErrorCode.XLoginDenied)]
    [InlineData(LegacyErrorCode.XLoginFailed)]
    [InlineData(LegacyErrorCode.XLoginRateLimited)]
    [InlineData(LegacyErrorCode.XLoginServiceUnavailable)]
    [InlineData(LegacyErrorCode.XLoginSuspended)]
    [InlineData(LegacyErrorCode.XRateLimited)]
    [InlineData(LegacyErrorCode.XRejected)]
    [InlineData(LegacyErrorCode.XTargetNotFound)]
    [InlineData(LegacyErrorCode.XTransientError)]
    [InlineData(LegacyErrorCode.XUserLookupFailed)]
    [InlineData(LegacyErrorCode.XWriteAmbiguous)]
    [InlineData(LegacyErrorCode.XWriteFailed)]
    public void SerializationRoundtrip_Works(LegacyErrorCode rawValue)
    {
        ApiEnum<string, LegacyErrorCode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, LegacyErrorCode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, LegacyErrorCode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, LegacyErrorCode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StructuredErrorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new StructuredError
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };

        ApiEnum<string, Code> expectedCode = Code.InvalidInput;
        string expectedMessage = "Invalid input. Check the request body.";
        ApiEnum<string, Type> expectedType = Type.InvalidRequestError;

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedMessage, model.Message);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new StructuredError
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<StructuredError>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new StructuredError
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<StructuredError>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Code> expectedCode = Code.InvalidInput;
        string expectedMessage = "Invalid input. Check the request body.";
        ApiEnum<string, Type> expectedType = Type.InvalidRequestError;

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new StructuredError
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new StructuredError
        {
            Code = Code.InvalidInput,
            Message = "Invalid input. Check the request body.",
            Type = Type.InvalidRequestError,
        };

        StructuredError copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CodeTest : TestBase
{
    [Theory]
    [InlineData(Code.InternalError)]
    [InlineData(Code.AccountAlreadyConnected)]
    [InlineData(Code.AccountNeedsReauth)]
    [InlineData(Code.AccountNotFound)]
    [InlineData(Code.AccountRequired)]
    [InlineData(Code.AccountRestricted)]
    [InlineData(Code.ApiKeyLimitReached)]
    [InlineData(Code.ArticleNotFound)]
    [InlineData(Code.DmNotPermitted)]
    [InlineData(Code.InvalidFormat)]
    [InlineData(Code.InvalidID)]
    [InlineData(Code.InvalidInput)]
    [InlineData(Code.InvalidParams)]
    [InlineData(Code.InvalidToolType)]
    [InlineData(Code.InvalidTweetID)]
    [InlineData(Code.InvalidTweetUrl)]
    [InlineData(Code.InvalidUserID)]
    [InlineData(Code.InvalidUserIds)]
    [InlineData(Code.InvalidUsername)]
    [InlineData(Code.InvalidJson)]
    [InlineData(Code.InsufficientCredits)]
    [InlineData(Code.LoginCooldown)]
    [InlineData(Code.LoginFailed)]
    [InlineData(Code.MediaDownloadFailed)]
    [InlineData(Code.MissingParams)]
    [InlineData(Code.MissingQuery)]
    [InlineData(Code.MonitorAlreadyExists)]
    [InlineData(Code.NoMedia)]
    [InlineData(Code.NoCredits)]
    [InlineData(Code.NoSubscription)]
    [InlineData(Code.NotFound)]
    [InlineData(Code.PaymentFailed)]
    [InlineData(Code.RateLimitExceeded)]
    [InlineData(Code.ServiceUnavailable)]
    [InlineData(Code.StyleNotFound)]
    [InlineData(Code.SubscriptionInactive)]
    [InlineData(Code.TweetNotFound)]
    [InlineData(Code.Unauthenticated)]
    [InlineData(Code.UnsupportedField)]
    [InlineData(Code.UserNotFound)]
    [InlineData(Code.BodyTooLarge)]
    [InlineData(Code.CheckoutUnavailable)]
    [InlineData(Code.ConnectionChallengeExpired)]
    [InlineData(Code.ConnectionChallengeInactive)]
    [InlineData(Code.DraftNotFound)]
    [InlineData(Code.FavoritersUnavailable)]
    [InlineData(Code.Forbidden)]
    [InlineData(Code.GuestWalletUnavailable)]
    [InlineData(Code.GuestWalletsDisabled)]
    [InlineData(Code.GuestWalletsUnavailable)]
    [InlineData(Code.IdempotencyConflict)]
    [InlineData(Code.IdempotencyKeyConflict)]
    [InlineData(Code.InvalidCommunityID)]
    [InlineData(Code.InvalidIdempotencyKey)]
    [InlineData(Code.InvalidListID)]
    [InlineData(Code.InvalidPaymentAmount)]
    [InlineData(Code.InvalidRange)]
    [InlineData(Code.LoginRateLimited)]
    [InlineData(Code.MissingIdempotencyKey)]
    [InlineData(Code.MissingIds)]
    [InlineData(Code.NoCachedStyle)]
    [InlineData(Code.PasskeyRequired)]
    [InlineData(Code.RateLimited)]
    [InlineData(Code.ReadRequestTimeout)]
    [InlineData(Code.RepliesIncomplete)]
    [InlineData(Code.SupportMediaRateLimit)]
    [InlineData(Code.SupportRequestRateLimit)]
    [InlineData(Code.TooManyIds)]
    [InlineData(Code.UnknownField)]
    [InlineData(Code.UnsupportedMediaType)]
    [InlineData(Code.WebhookInactive)]
    [InlineData(Code.WriteTrackingUnavailable)]
    [InlineData(Code.XWriteUnconfirmed)]
    [InlineData(Code.XAccountFeatureRequired)]
    [InlineData(Code.XAccountProtected)]
    [InlineData(Code.XAccountSuspended)]
    [InlineData(Code.XApiRateLimited)]
    [InlineData(Code.XApiUnavailable)]
    [InlineData(Code.XApiUnauthorized)]
    [InlineData(Code.XAuthFailure)]
    [InlineData(Code.XContentTooLong)]
    [InlineData(Code.XDailyLimit)]
    [InlineData(Code.XDmNotAllowed)]
    [InlineData(Code.XDuplicateAction)]
    [InlineData(Code.XLoginAuthFailed)]
    [InlineData(Code.XLoginChallenge)]
    [InlineData(Code.XLoginDenied)]
    [InlineData(Code.XLoginFailed)]
    [InlineData(Code.XLoginRateLimited)]
    [InlineData(Code.XLoginServiceUnavailable)]
    [InlineData(Code.XLoginSuspended)]
    [InlineData(Code.XRateLimited)]
    [InlineData(Code.XRejected)]
    [InlineData(Code.XTargetNotFound)]
    [InlineData(Code.XTransientError)]
    [InlineData(Code.XUserLookupFailed)]
    [InlineData(Code.XWriteAmbiguous)]
    [InlineData(Code.XWriteFailed)]
    public void Validation_Works(Code rawValue)
    {
        ApiEnum<string, Code> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Code>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<XTwitterScraperInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Code.InternalError)]
    [InlineData(Code.AccountAlreadyConnected)]
    [InlineData(Code.AccountNeedsReauth)]
    [InlineData(Code.AccountNotFound)]
    [InlineData(Code.AccountRequired)]
    [InlineData(Code.AccountRestricted)]
    [InlineData(Code.ApiKeyLimitReached)]
    [InlineData(Code.ArticleNotFound)]
    [InlineData(Code.DmNotPermitted)]
    [InlineData(Code.InvalidFormat)]
    [InlineData(Code.InvalidID)]
    [InlineData(Code.InvalidInput)]
    [InlineData(Code.InvalidParams)]
    [InlineData(Code.InvalidToolType)]
    [InlineData(Code.InvalidTweetID)]
    [InlineData(Code.InvalidTweetUrl)]
    [InlineData(Code.InvalidUserID)]
    [InlineData(Code.InvalidUserIds)]
    [InlineData(Code.InvalidUsername)]
    [InlineData(Code.InvalidJson)]
    [InlineData(Code.InsufficientCredits)]
    [InlineData(Code.LoginCooldown)]
    [InlineData(Code.LoginFailed)]
    [InlineData(Code.MediaDownloadFailed)]
    [InlineData(Code.MissingParams)]
    [InlineData(Code.MissingQuery)]
    [InlineData(Code.MonitorAlreadyExists)]
    [InlineData(Code.NoMedia)]
    [InlineData(Code.NoCredits)]
    [InlineData(Code.NoSubscription)]
    [InlineData(Code.NotFound)]
    [InlineData(Code.PaymentFailed)]
    [InlineData(Code.RateLimitExceeded)]
    [InlineData(Code.ServiceUnavailable)]
    [InlineData(Code.StyleNotFound)]
    [InlineData(Code.SubscriptionInactive)]
    [InlineData(Code.TweetNotFound)]
    [InlineData(Code.Unauthenticated)]
    [InlineData(Code.UnsupportedField)]
    [InlineData(Code.UserNotFound)]
    [InlineData(Code.BodyTooLarge)]
    [InlineData(Code.CheckoutUnavailable)]
    [InlineData(Code.ConnectionChallengeExpired)]
    [InlineData(Code.ConnectionChallengeInactive)]
    [InlineData(Code.DraftNotFound)]
    [InlineData(Code.FavoritersUnavailable)]
    [InlineData(Code.Forbidden)]
    [InlineData(Code.GuestWalletUnavailable)]
    [InlineData(Code.GuestWalletsDisabled)]
    [InlineData(Code.GuestWalletsUnavailable)]
    [InlineData(Code.IdempotencyConflict)]
    [InlineData(Code.IdempotencyKeyConflict)]
    [InlineData(Code.InvalidCommunityID)]
    [InlineData(Code.InvalidIdempotencyKey)]
    [InlineData(Code.InvalidListID)]
    [InlineData(Code.InvalidPaymentAmount)]
    [InlineData(Code.InvalidRange)]
    [InlineData(Code.LoginRateLimited)]
    [InlineData(Code.MissingIdempotencyKey)]
    [InlineData(Code.MissingIds)]
    [InlineData(Code.NoCachedStyle)]
    [InlineData(Code.PasskeyRequired)]
    [InlineData(Code.RateLimited)]
    [InlineData(Code.ReadRequestTimeout)]
    [InlineData(Code.RepliesIncomplete)]
    [InlineData(Code.SupportMediaRateLimit)]
    [InlineData(Code.SupportRequestRateLimit)]
    [InlineData(Code.TooManyIds)]
    [InlineData(Code.UnknownField)]
    [InlineData(Code.UnsupportedMediaType)]
    [InlineData(Code.WebhookInactive)]
    [InlineData(Code.WriteTrackingUnavailable)]
    [InlineData(Code.XWriteUnconfirmed)]
    [InlineData(Code.XAccountFeatureRequired)]
    [InlineData(Code.XAccountProtected)]
    [InlineData(Code.XAccountSuspended)]
    [InlineData(Code.XApiRateLimited)]
    [InlineData(Code.XApiUnavailable)]
    [InlineData(Code.XApiUnauthorized)]
    [InlineData(Code.XAuthFailure)]
    [InlineData(Code.XContentTooLong)]
    [InlineData(Code.XDailyLimit)]
    [InlineData(Code.XDmNotAllowed)]
    [InlineData(Code.XDuplicateAction)]
    [InlineData(Code.XLoginAuthFailed)]
    [InlineData(Code.XLoginChallenge)]
    [InlineData(Code.XLoginDenied)]
    [InlineData(Code.XLoginFailed)]
    [InlineData(Code.XLoginRateLimited)]
    [InlineData(Code.XLoginServiceUnavailable)]
    [InlineData(Code.XLoginSuspended)]
    [InlineData(Code.XRateLimited)]
    [InlineData(Code.XRejected)]
    [InlineData(Code.XTargetNotFound)]
    [InlineData(Code.XTransientError)]
    [InlineData(Code.XUserLookupFailed)]
    [InlineData(Code.XWriteAmbiguous)]
    [InlineData(Code.XWriteFailed)]
    public void SerializationRoundtrip_Works(Code rawValue)
    {
        ApiEnum<string, Code> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Code>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Code>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Code>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(Type.ApiError)]
    [InlineData(Type.AuthenticationError)]
    [InlineData(Type.BillingError)]
    [InlineData(Type.DependencyError)]
    [InlineData(Type.InvalidRequestError)]
    [InlineData(Type.PermissionError)]
    [InlineData(Type.RateLimitError)]
    public void Validation_Works(Type rawValue)
    {
        ApiEnum<string, Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<XTwitterScraperInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Type.ApiError)]
    [InlineData(Type.AuthenticationError)]
    [InlineData(Type.BillingError)]
    [InlineData(Type.DependencyError)]
    [InlineData(Type.InvalidRequestError)]
    [InlineData(Type.PermissionError)]
    [InlineData(Type.RateLimitError)]
    public void SerializationRoundtrip_Works(Type rawValue)
    {
        ApiEnum<string, Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using XTwitterScraper.Core;
using XTwitterScraper.Exceptions;
using XTwitterScraper.Models.Compose;

namespace XTwitterScraper.Tests.Models.Compose;

public class ComposeWritingTest : TestBase
{
    const string Draft = """
        {
          "text": "Compare the estimated row count with the actual count for each step.",
          "rank": 1,
          "humanScore": 77.5,
          "detectorScores": { "deberta": 68.5, "modernbert": 79, "roberta": 86 },
          "voiceGate": { "passed": true, "score": 93.5 }
        }
        """;

    const string Writing =
        """{ "step": "humanize", "generated": true, "creditsCharged": 1, "drafts": ["""
        + Draft
        + """
            ], "before": {
              "humanScore": 12.5,
              "detectorScores": { "deberta": 10, "modernbert": 12.5, "roberta": 15 }
            } }
            """;

    const string Generation =
        """{ "generated": true, "creditsCharged": 1, "nextStep": "Pick one.", "drafts": ["""
        + Draft
        + "] }";

    const string Prepare = """
        {
          "contentRules": [],
          "engagementMultipliers": [],
          "engagementVelocity": "Not published.",
          "followUpQuestions": [],
          "intentUrl": "https://example.com",
          "nextStep": "Answer the questions.",
          "radarRecommendations": [],
          "scorerWeights": [],
          "source": "Public repository.",
          "topPenalties": []
        }
        """;

    const string Refine = """
        {
          "compositionGuidance": ["Name the audience."],
          "examplePatterns": [],
          "intentUrl": "https://example.com",
          "nextStep": "Write the draft."
        }
        """;

    const string Score = """
        {
          "checklist": [{ "factor": "Draft contains text", "passed": true }],
          "nextStep": "Publish the draft.",
          "passed": true,
          "passedCount": 1,
          "topSuggestion": "Read the draft.",
          "totalChecks": 1
        }
        """;

    static JsonElement Parse(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    static Body ReadBody(string json) =>
        JsonSerializer.Deserialize<Body>(json, ModelBase.SerializerOptions)!;

    static ComposeCreateResponse ReadResponse(string json) =>
        JsonSerializer.Deserialize<ComposeCreateResponse>(json, ModelBase.SerializerOptions)!;

    static async Task AssertSends(Body body, string expected)
    {
        body.Validate();
        using var content = new ComposeCreateParams { Body = body }.BodyContent()!;
        var sent = await content.ReadAsStringAsync(
#if NET
            TestContext.Current.CancellationToken
#endif
        );

        Assert.True(JsonElement.DeepEquals(Parse(expected), Parse(sent)), sent);
        var read = ReadBody(expected);
        read.Validate();
        Assert.Equal(body, read);
    }

    [Fact]
    public Task GenerateStepSendsTheDraftCount() =>
        AssertSends(
            new ComposeGenerateRequest
            {
                Topic = "Query plans",
                CandidateCount = 8,
                Goal = Goal.Authority,
                StyleUsername = "example_user",
            },
            """
            {
              "step": "generate",
              "topic": "Query plans",
              "candidateCount": 8,
              "goal": "authority",
              "styleUsername": "example_user"
            }
            """
        );

    [Fact]
    public Task ComposeStepCanRequestDrafts() =>
        AssertSends(
            new ComposePrepareRequest
            {
                Topic = "Query plans",
                Generate = true,
                CandidateCount = 2,
            },
            """{"step":"compose","topic":"Query plans","generate":true,"candidateCount":2}"""
        );

    [Fact]
    public Task RefineStepCanDeclineDrafts() =>
        AssertSends(
            new ComposeRefineRequest
            {
                Topic = "Query plans",
                Goal = ComposeRefineRequestGoal.Authority,
                Tone = "plain",
                Generate = false,
                CandidateCount = 1,
            },
            """
            {
              "step": "refine",
              "topic": "Query plans",
              "goal": "authority",
              "tone": "plain",
              "generate": false,
              "candidateCount": 1
            }
            """
        );

    [Fact]
    public Task ReplySendsTheTargetText() =>
        AssertSends(
            new ComposeTargetTextRequest
            {
                Step = ComposeTargetStep.Reply,
                TargetText = "How do you find a slow query?",
                AdditionalContext = "Compare row counts.",
                StyleUsername = "example_user",
                Tone = "direct",
            },
            """
            {
              "step": "reply",
              "targetText": "How do you find a slow query?",
              "additionalContext": "Compare row counts.",
              "styleUsername": "example_user",
              "tone": "direct"
            }
            """
        );

    [Fact]
    public Task QuoteSendsTheSavedPostID() =>
        AssertSends(
            new ComposeTargetIdRequest
            {
                Step = ComposeTargetStep.Quote,
                TweetID = "1900000000000000000",
                AdditionalContext = "Compare row counts.",
                StyleUsername = "example_user",
                Tone = "direct",
            },
            """
            {
              "step": "quote",
              "tweetId": "1900000000000000000",
              "additionalContext": "Compare row counts.",
              "styleUsername": "example_user",
              "tone": "direct"
            }
            """
        );

    [Fact]
    public Task HumanizeSendsTheDraft() =>
        AssertSends(
            new ComposeHumanizeRequest
            {
                Draft = "The query spent most of its time on a sort.",
                AdditionalContext = "Keep the word sort.",
                StyleUsername = "example_user",
                Tone = "direct",
            },
            """
            {
              "step": "humanize",
              "draft": "The query spent most of its time on a sort.",
              "additionalContext": "Keep the word sort.",
              "styleUsername": "example_user",
              "tone": "direct"
            }
            """
        );

    [Fact]
    public Task ThreadSendsThePostCount() =>
        AssertSends(
            new ComposeThreadRequest
            {
                Topic = "Query plans",
                AdditionalContext = "Write in Spanish",
                StyleUsername = "example_user",
                Tone = "direct",
                Count = 7,
            },
            """
            {
              "step": "thread",
              "topic": "Query plans",
              "additionalContext": "Write in Spanish",
              "styleUsername": "example_user",
              "tone": "direct",
              "count": 7
            }
            """
        );

    [Fact]
    public Task HooksSendTheOpeningCount() =>
        AssertSends(
            new ComposeHooksRequest
            {
                Topic = "Slow queries",
                AdditionalContext = "Write in Spanish",
                StyleUsername = "example_user",
                Tone = "direct",
                Count = 5,
            },
            """
            {
              "step": "hooks",
              "topic": "Slow queries",
              "additionalContext": "Write in Spanish",
              "styleUsername": "example_user",
              "tone": "direct",
              "count": 5
            }
            """
        );

    [Theory]
    [InlineData("""{"step":"compose","topic":"t"}""", 0, "compose", "t")]
    [InlineData(
        """{"step":"refine","topic":"t","goal":"authority","tone":"x"}""",
        1,
        "refine",
        "t"
    )]
    [InlineData("""{"step":"score","draft":"d"}""", 2, "score", null)]
    [InlineData("""{"step":"generate","topic":"t"}""", 3, "generate", "t")]
    [InlineData("""{"step":"reply","targetText":"p"}""", 4, "reply", null)]
    [InlineData("""{"step":"quote","tweetId":"1"}""", 5, "quote", null)]
    [InlineData("""{"step":"humanize","draft":"d"}""", 6, "humanize", null)]
    [InlineData("""{"step":"thread","topic":"t"}""", 7, "thread", "t")]
    [InlineData("""{"step":"hooks","topic":"t"}""", 8, "hooks", "t")]
    public void EachStepPicksItsRequest(string json, int variant, string step, string? topic)
    {
        var body = ReadBody(json);

        Assert.Equal(step, body.Step.GetString());
        Assert.Equal(topic, body.Topic);
        List<bool> picked =
        [
            body.TryPickComposePrepareRequest(out _),
            body.TryPickComposeRefineRequest(out _),
            body.TryPickComposeScoreRequest(out _),
            body.TryPickComposeGenerateRequest(out _),
            body.TryPickComposeTargetTextRequest(out _),
            body.TryPickComposeTargetIdRequest(out _),
            body.TryPickComposeHumanizeRequest(out _),
            body.TryPickComposeThreadRequest(out _),
            body.TryPickComposeHooksRequest(out _),
        ];
        Assert.Equal(variant, Assert.Single(Indexes(picked)));
        Assert.Equal(
            variant,
            body.Match(_ => 0, _ => 1, _ => 2, _ => 3, _ => 4, _ => 5, _ => 6, _ => 7, _ => 8)
        );
        var switched = -1;
        body.Switch(
            _ => switched = 0,
            _ => switched = 1,
            _ => switched = 2,
            _ => switched = 3,
            _ => switched = 4,
            _ => switched = 5,
            _ => switched = 6,
            _ => switched = 7,
            _ => switched = 8
        );
        Assert.Equal(variant, switched);
        if (variant < 3)
        {
            Assert.Equal(variant, body.Match(_ => 0, _ => 1, _ => 2));
        }
        else
        {
            Assert.Throws<XTwitterScraperInvalidDataException>(() =>
                body.Match(_ => 0, _ => 1, _ => 2)
            );
            Assert.Throws<XTwitterScraperInvalidDataException>(() =>
                body.Switch(_ => { }, _ => { }, _ => { })
            );
        }
    }

    [Theory]
    [InlineData("""{"step":"unknown","topic":"t"}""")]
    [InlineData("""{"step":"reply"}""")]
    public void UnreadableStepFailsValidation(string json)
    {
        var body = ReadBody(json);

        Assert.Throws<XTwitterScraperInvalidDataException>(() => body.Validate());
        Assert.Throws<XTwitterScraperInvalidDataException>(() =>
            body.Match(_ => 0, _ => 1, _ => 2, _ => 3, _ => 4, _ => 5, _ => 6, _ => 7, _ => 8)
        );
        Assert.Throws<XTwitterScraperInvalidDataException>(() =>
            body.Switch(
                _ => { },
                _ => { },
                _ => { },
                _ => { },
                _ => { },
                _ => { },
                _ => { },
                _ => { },
                _ => { }
            )
        );
    }

    [Theory]
    [InlineData(Prepare, 0, "Answer the questions.")]
    [InlineData(Refine, 1, "Write the draft.")]
    [InlineData(Score, 2, "Publish the draft.")]
    [InlineData(Writing, 3, null)]
    [InlineData(Generation, 4, "Pick one.")]
    public void EachAnswerPicksItsResult(string json, int variant, string? nextStep)
    {
        var response = ReadResponse(json);

        response.Validate();
        Assert.Equal(nextStep, response.NextStep);
        Assert.Equal(variant < 2 ? "https://example.com" : null, response.IntentUrl);
        List<bool> picked =
        [
            response.TryPickPrepareResult(out _),
            response.TryPickRefineResult(out _),
            response.TryPickScoreResult(out _),
            response.TryPickWritingResult(out _),
            response.TryPickGenerationResult(out _),
        ];
        Assert.Equal(variant, Assert.Single(Indexes(picked)));
        Assert.Equal(variant, response.Match(_ => 0, _ => 1, _ => 2, _ => 3, _ => 4));
        var switched = -1;
        response.Switch(
            _ => switched = 0,
            _ => switched = 1,
            _ => switched = 2,
            _ => switched = 3,
            _ => switched = 4
        );
        Assert.Equal(variant, switched);
        if (variant < 3)
        {
            Assert.Equal(variant, response.Match(_ => 0, _ => 1, _ => 2));
        }
        else
        {
            Assert.Throws<XTwitterScraperInvalidDataException>(() =>
                response.Match(_ => 0, _ => 1, _ => 2)
            );
            Assert.Throws<XTwitterScraperInvalidDataException>(() =>
                response.Switch(_ => { }, _ => { }, _ => { })
            );
        }
        Assert.Equal(response, ReadResponse(JsonSerializer.Serialize(response)));
    }

    [Fact]
    public void UnreadableAnswerFailsValidation()
    {
        var response = ReadResponse("{}");

        Assert.Throws<XTwitterScraperInvalidDataException>(() => response.Validate());
        Assert.Throws<XTwitterScraperInvalidDataException>(() =>
            response.Match(_ => 0, _ => 1, _ => 2, _ => 3, _ => 4)
        );
        Assert.Throws<XTwitterScraperInvalidDataException>(() =>
            response.Switch(_ => { }, _ => { }, _ => { }, _ => { }, _ => { })
        );
    }

    [Fact]
    public void HumanizeReadsTheScoresBeforeAndAfter()
    {
        Assert.True(ReadResponse(Writing).TryPickWritingResult(out var result));

        Assert.Equal(ComposeWritingStep.Humanize, result.Step.Value());
        Assert.True(result.Generated);
        Assert.Equal(1, result.CreditsCharged);
        Assert.Null(result.FallbackReason);
        Assert.NotNull(result.Before);
        Assert.Equal(12.5, result.Before.HumanScore);
        Assert.Equal(10, result.Before.DetectorScores.Deberta);
        Assert.Equal(12.5, result.Before.DetectorScores.Modernbert);
        Assert.Equal(15, result.Before.DetectorScores.Roberta);
        var draft = Assert.Single(result.Drafts);
        Assert.StartsWith("Compare the estimated", draft.Text);
        Assert.Equal(77.5, draft.HumanScore);
        Assert.Equal(68.5, draft.DetectorScores.Deberta);
        Assert.True(draft.VoiceGate.Passed);
        Assert.Equal(93.5, draft.VoiceGate.Score);
        Assert.Equal(1, draft.RawData["rank"].GetInt64());
    }

    [Fact]
    public void FailedWritingReadsTheReason()
    {
        var response = ReadResponse(
            """
            {
              "step": "thread",
              "generated": false,
              "creditsCharged": 0,
              "drafts": [],
              "fallbackReason": "all_candidates_rejected"
            }
            """
        );

        Assert.True(response.TryPickWritingResult(out var result));
        Assert.False(result.Generated);
        Assert.Empty(result.Drafts);
        Assert.Null(result.Before);
        Assert.Equal(ComposeFallbackReason.AllCandidatesRejected, result.FallbackReason?.Value());
    }

    [Theory]
    [InlineData(Prepare, "source")]
    [InlineData(Refine, "compositionGuidance")]
    public void FailedGenerationReadsTheReasonAndKeepsTheGuidance(string guidance, string field)
    {
        var answer = JsonSerializer.Deserialize<Dictionary<string, object>>(guidance)!;
        answer["generated"] = false;
        answer["creditsCharged"] = 0;
        answer["drafts"] = new List<string>();
        answer["fallbackReason"] = "detector_unavailable";

        var response = ReadResponse(JsonSerializer.Serialize(answer));

        Assert.True(response.TryPickGenerationResult(out var result));
        Assert.False(result.Generated);
        Assert.Equal(0, result.CreditsCharged);
        Assert.Empty(result.Drafts);
        Assert.Equal("detector_unavailable", result.FallbackReason);
        Assert.True(
            JsonElement.DeepEquals(Parse(guidance).GetProperty(field), result.RawData[field])
        );
    }

    [Theory]
    [InlineData(ComposeTargetStep.Reply, "reply")]
    [InlineData(ComposeTargetStep.Quote, "quote")]
    public void EachTargetStepReadsAndWritesItsValue(ComposeTargetStep step, string wire)
    {
        ApiEnum<string, ComposeTargetStep> value = step;
        ApiEnum<string, ComposeTargetStep> read = wire;

        Assert.Equal(wire, value.Raw());
        Assert.Equal(step, read.Value());
    }

    [Theory]
    [InlineData(ComposeWritingStep.Reply, "reply")]
    [InlineData(ComposeWritingStep.Quote, "quote")]
    [InlineData(ComposeWritingStep.Humanize, "humanize")]
    [InlineData(ComposeWritingStep.Thread, "thread")]
    [InlineData(ComposeWritingStep.Hooks, "hooks")]
    public void EachWritingStepReadsAndWritesItsValue(ComposeWritingStep step, string wire)
    {
        ApiEnum<string, ComposeWritingStep> value = step;
        ApiEnum<string, ComposeWritingStep> read = wire;

        Assert.Equal(wire, value.Raw());
        Assert.Equal(step, read.Value());
    }

    [Theory]
    [InlineData(ComposeFallbackReason.Unconfigured, "unconfigured")]
    [InlineData(ComposeFallbackReason.InferenceUnavailable, "inference_unavailable")]
    [InlineData(ComposeFallbackReason.DetectorUnavailable, "detector_unavailable")]
    [InlineData(ComposeFallbackReason.VoiceGateUnavailable, "voice_gate_unavailable")]
    [InlineData(ComposeFallbackReason.AllCandidatesRejected, "all_candidates_rejected")]
    public void EachFallbackReasonReadsAndWritesItsValue(ComposeFallbackReason reason, string wire)
    {
        ApiEnum<string, ComposeFallbackReason> value = reason;
        ApiEnum<string, ComposeFallbackReason> read = wire;

        Assert.Equal(wire, value.Raw());
        Assert.Equal(reason, read.Value());
    }

    static List<int> Indexes(List<bool> picked)
    {
        List<int> indexes = [];
        for (var index = 0; index < picked.Count; index++)
        {
            if (picked[index])
            {
                indexes.Add(index);
            }
        }
        return indexes;
    }
}

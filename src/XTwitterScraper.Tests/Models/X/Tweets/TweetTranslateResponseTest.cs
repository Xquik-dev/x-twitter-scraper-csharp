// SPDX-FileCopyrightText: 2026 Xquik contributors
//
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using XTwitterScraper.Core;
using XTwitterScraper.Models.X.Tweets;

namespace XTwitterScraper.Tests.Models.X.Tweets;

public class TweetTranslateResponseTest : TestBase
{
    [Fact]
    public void NullTranslation_Works()
    {
        var model = JsonSerializer.Deserialize<TweetTranslateResponse>(
            """{"translation":null,"message":"X returned no translation for this post."}""",
            ModelBase.SerializerOptions
        );

        Assert.NotNull(model);
        Assert.Null(model.Translation);
        Assert.Equal("X returned no translation for this post.", model.Message);
        model.Validate();
    }
}

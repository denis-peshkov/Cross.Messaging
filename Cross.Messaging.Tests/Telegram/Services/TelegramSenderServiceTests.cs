namespace Cross.Messaging.Tests.Telegram.Services;

public sealed class TelegramSenderServiceTests
{
    [Test]
    [Category("Unit")]
    public async Task GivenPictureAndMessageOk_WhenPublish_ThenReturnsZero()
    {
        var sut = CreateSut(alwaysOk: true);

        var result = await sut.PublishToTelegramChannel("@channel", "post", "https://example.com/p.jpg");

        result.Should().Be(0);
    }

    [Test]
    [Category("Unit")]
    public async Task GivenOnlyPictureOk_WhenPublish_ThenReturnsOne()
    {
        var sut = CreateSut(pictureOk: true, messageOk: false);

        var result = await sut.PublishToTelegramChannel("@channel", "post", "https://example.com/p.jpg");

        result.Should().Be(1);
    }

    [Test]
    [Category("Unit")]
    public async Task GivenPictureFails_WhenPublish_ThenReturnsTwo()
    {
        var sut = CreateSut(pictureOk: false, messageOk: true);

        var result = await sut.PublishToTelegramChannel("@channel", "post", "https://example.com/p.jpg");

        result.Should().Be(2);
    }

    [Test]
    [Category("Unit")]
    public async Task GivenShortMessage_WhenSend_ThenUsesSendMessageOnly()
    {
        var uris = new List<string>();
        var sut = CreateSutRecording(uris, messageId: 1);

        var ok = await sut.SendMessage("hello", "@channel");

        ok.Should().BeTrue();
        uris.Should().ContainSingle(u => u.Contains("sendMessage", StringComparison.Ordinal));
        uris.Should().NotContain(u => u.Contains("editMessageText", StringComparison.Ordinal));
    }

    [Test]
    [Category("Unit")]
    public async Task GivenOversizedMessage_WhenSend_ThenCreatesTemplateThenEditsEachChunk()
    {
        var uris = new List<string>();
        var sut = CreateSutRecording(uris, messageId: 42);
        var text = new string('a', TelegramSenderService.MaxMessageTextLength + 10) + "\n" + new string('b', 20);

        var ok = await sut.SendMessage(text, "@channel");

        ok.Should().BeTrue();
        var templates = uris.Count(u => u.Contains("sendMessage", StringComparison.Ordinal));
        var edits = uris.Count(u => u.Contains("editMessageText", StringComparison.Ordinal));
        templates.Should().Be(edits).And.BeGreaterThan(1);
        uris.Should().Contain(u => u.Contains("message_id=42", StringComparison.Ordinal));
    }

    [Test]
    [Category("Unit")]
    public void GivenLongLineWithoutBreaks_WhenSplit_ThenHardSplitsWithoutLosingText()
    {
        var text = new string('x', 5000);

        var chunks = TelegramSenderService.SplitMessageText(text, 4096);

        chunks.Should().HaveCount(2);
        string.Concat(chunks).Should().Be(text);
        chunks[0].Length.Should().Be(4096);
        chunks[1].Length.Should().Be(5000 - 4096);
    }

    [Test]
    [Category("Unit")]
    public void GivenNewlines_WhenSplit_ThenPrefersLineBoundaries()
    {
        var text = new string('a', 4000) + "\n" + new string('b', 200);

        var chunks = TelegramSenderService.SplitMessageText(text, 4096);

        chunks.Should().HaveCount(2);
        chunks[0].Should().Be(new string('a', 4000));
        chunks[1].Should().Be(new string('b', 200));
    }

    private static TelegramSenderService CreateSut(bool alwaysOk)
        => CreateSut(pictureOk: alwaysOk, messageOk: alwaysOk);

    private static TelegramSenderService CreateSut(bool pictureOk, bool messageOk)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync((HttpRequestMessage request, CancellationToken _) =>
            {
                var uri = request.RequestUri?.AbsoluteUri ?? string.Empty;
                var ok = uri.Contains("sendPhoto", StringComparison.Ordinal)
                    ? pictureOk
                    : messageOk;
                var body = ok
                    ? """{"ok":true,"result":{"message_id":1}}"""
                    : """{"ok":false}""";
                return new HttpResponseMessage(ok ? HttpStatusCode.OK : HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(body),
                };
            });

        return CreateService(handler.Object);
    }

    private static TelegramSenderService CreateSutRecording(List<string> uris, long messageId)
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync((HttpRequestMessage request, CancellationToken _) =>
            {
                var uri = request.RequestUri?.AbsoluteUri ?? string.Empty;
                uris.Add(uri);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        $"{{\"ok\":true,\"result\":{{\"message_id\":{messageId}}}}}"),
                };
            });

        return CreateService(handler.Object);
    }

    private static TelegramSenderService CreateService(HttpMessageHandler handler)
    {
        var options = new Mock<IOptionsSnapshot<TelegramOptions>>();
        options.Setup(o => o.Value).Returns(new TelegramOptions
        {
            Api = "https://api.telegram.org/bot",
            Token = "123:ABC",
        });

        return new TelegramSenderService(
            NullLogger<TelegramSenderService>.Instance,
            options.Object,
            new HttpClient(handler));
    }
}

namespace Cross.Messaging.Tests.Sms.Providers;

[Category("Unit")]
public sealed class IntisTeleSmsProviderTests
{
    [Test]
    public void GetProviderKind_ShouldBeIntistele()
    {
        var sut = new IntisTeleSmsProvider(new HttpClient());

        sut.GetProviderKind().Should().Be(SmsProviderEnum.IntisTele);
    }

    [Test]
    public async Task SendAsync_WhenSuccess_ReturnsEmptyMessageId()
    {
        HttpRequestMessage? captured = null;
        string? body = null;
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Returns<HttpRequestMessage, CancellationToken>(async (request, _) =>
            {
                captured = request;
                body = request.Content is null
                    ? null
                    : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("ok"),
                };
            });

        var sut = new IntisTeleSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.intistele.example/send",
            ApiKey = "basic-token",
            From = "SENDER",
        };

        var id = await sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        id.Should().BeEmpty();
        captured.Should().NotBeNull();
        captured!.Method.Should().Be(HttpMethod.Post);
        captured.Headers.Authorization!.Scheme.Should().Be("Basic");
        captured.Headers.Authorization.Parameter.Should().Be("basic-token");
        using var document = JsonDocument.Parse(body!);
        document.RootElement.GetProperty("destination").GetString().Should().Be("+380501112233");
        document.RootElement.GetProperty("originator").GetString().Should().Be("SENDER");
        document.RootElement.GetProperty("text").GetString().Should().Be("hello");
    }

    [Test]
    public async Task GivenNullOptions_WhenSend_ThenThrowsArgumentNullException()
    {
        var sut = new IntisTeleSmsProvider(new HttpClient());

        var act = () => sut.SendAsync("+380501112233", "hello", null!, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("options");
    }

    [Test]
    public async Task GivenMissingApi_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new IntisTeleSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions { ApiKey = "basic-token", From = "SENDER" };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Api*");
    }

    [Test]
    public async Task GivenMissingApiKey_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new IntisTeleSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.intistele.example/send",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*ApiKey*");
    }

    [Test]
    public async Task GivenMissingFrom_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new IntisTeleSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.intistele.example/send",
            ApiKey = "basic-token",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*From*");
    }

    [Test]
    public async Task GivenHttpError_WhenSend_ThenThrowsWithStatusAndBody()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("denied"),
            });

        var sut = new IntisTeleSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.intistele.example/send",
            ApiKey = "basic-token",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("401");
        exception.Which.Message.Should().Contain("denied");
    }

    [Test]
    public async Task GivenHttpErrorWithEmptyBody_WhenSend_ThenThrowsWithoutBodySnippet()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadGateway)
            {
                Content = new StringContent(string.Empty),
            });

        var sut = new IntisTeleSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.intistele.example/send",
            ApiKey = "basic-token",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("502");
        exception.Which.Message.Should().EndWith("Response: ");
    }

    [Test]
    public async Task GivenHttpErrorWithLongBody_WhenSend_ThenTruncatesResponse()
    {
        var longBody = new string('y', 600);
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent(longBody),
            });

        var sut = new IntisTeleSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.intistele.example/send",
            ApiKey = "basic-token",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("...");
        exception.Which.Message.Should().NotContain(longBody);
    }
}

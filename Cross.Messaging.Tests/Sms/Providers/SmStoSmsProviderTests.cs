namespace Cross.Messaging.Tests.Sms.Providers;

[Category("Unit")]
public sealed class SmStoSmsProviderTests
{
    [Test]
    public void GetProviderKind_ShouldBeSmsTo()
    {
        var sut = new SMStoSmsProvider(new HttpClient());

        sut.GetProviderKind().Should().Be(SmsProviderEnum.SMSto);
    }

    [Test]
    public async Task SendAsync_WhenSuccess_ReturnsEmptyMessageId()
    {
        HttpRequestMessage? captured = null;
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync((HttpRequestMessage request, CancellationToken _) =>
            {
                captured = request;
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("ok"),
                };
            });

        var sut = new SMStoSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.sms.to.example/sms/send",
            ApiKey = "KEY",
            From = "SENDER",
        };

        var id = await sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        id.Should().BeEmpty();
        captured.Should().NotBeNull();
        captured!.Method.Should().Be(HttpMethod.Get);
        captured.RequestUri!.ToString().Should().Contain("api_key=KEY");
        captured.RequestUri.ToString().Should().Contain("message=hello");
        captured.RequestUri.ToString().Should().Contain("to=");
        captured.RequestUri.ToString().Should().Contain("sender_id=SENDER");
    }

    [Test]
    public async Task GivenNullOptions_WhenSend_ThenThrowsArgumentNullException()
    {
        var sut = new SMStoSmsProvider(new HttpClient());

        var act = () => sut.SendAsync("+15551234567", "hello", null!, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("options");
    }

    [Test]
    public async Task GivenMissingApi_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new SMStoSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions { ApiKey = "KEY", From = "SENDER" };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Api*");
    }

    [Test]
    public async Task GivenMissingApiKey_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new SMStoSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.sms.to.example/sms/send",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*ApiKey*");
    }

    [Test]
    public async Task GivenMissingFrom_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new SMStoSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.sms.to.example/sms/send",
            ApiKey = "KEY",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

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
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("bad request"),
            });

        var sut = new SMStoSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.sms.to.example/sms/send",
            ApiKey = "KEY",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("400");
        exception.Which.Message.Should().Contain("bad request");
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

        var sut = new SMStoSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.sms.to.example/sms/send",
            ApiKey = "KEY",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("502");
        exception.Which.Message.Should().EndWith("Response: ");
    }

    [Test]
    public async Task GivenHttpErrorWithLongBody_WhenSend_ThenTruncatesResponse()
    {
        var longBody = new string('x', 600);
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

        var sut = new SMStoSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.sms.to.example/sms/send",
            ApiKey = "KEY",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("...");
        exception.Which.Message.Should().NotContain(longBody);
    }
}

namespace Cross.Messaging.Tests.Sms.Providers;

public sealed class MessaggioSmsProviderTests
{
    [Test]
    [Category("Unit")]
    public void GivenProvider_WhenGetProviderKind_ThenReturnsMessaggio()
    {
        var sut = new MessaggioSmsProvider(new HttpClient());

        sut.GetProviderKind().Should().Be(SmsProviderEnum.Messaggio);
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMessageIdInBody_WhenSendSucceeds_ThenReturnsMessageId()
    {
        HttpRequestMessage? captured = null;
        string? requestBody = null;
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Returns<HttpRequestMessage, CancellationToken>(async (request, _) =>
            {
                captured = request;
                requestBody = request.Content is null
                    ? null
                    : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """{"accepted_at":"2021-04-02T15-14-26Z","messages":[{"recipient":{"phone":"+15551234567"},"message_id":"ff1ca1f9-94f2-4e43-97ed-a4ca672957c1"}]}"""),
                };
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var id = await sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        id.Should().Be("ff1ca1f9-94f2-4e43-97ed-a4ca672957c1");
        captured.Should().NotBeNull();
        captured!.Method.Should().Be(HttpMethod.Post);
        captured.Headers.Authorization!.Scheme.Should().Be("Bearer");
        captured.Headers.Authorization.Parameter.Should().Be("TOKEN");
        using var document = JsonDocument.Parse(requestBody!);
        document.RootElement.GetProperty("recipients")[0].GetProperty("phone").GetString().Should().Be("+15551234567");
        document.RootElement.GetProperty("sms").GetProperty("from").GetString().Should().Be("SENDER");
        document.RootElement.GetProperty("sms").GetProperty("content")[0].GetProperty("text").GetString().Should().Be("hello");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenRecipientErrorInBody_WhenHttpOk_ThenThrowsInvalidOperationException()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"messages":[{"recipient":{"phone":"123-bad-phone"},"error":{"title":"Invalid phone number","detail":"invalid phone number"}}]}"""),
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("123-bad-phone", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Invalid phone number*invalid phone number*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenHttpOkWithoutMessageId_WhenSend_ThenThrowsInvalidOperationException()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"messages":[{"recipient":{"phone":"+15551234567"}}]}"""),
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*message id*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenNullOptions_WhenSend_ThenThrowsArgumentNullException()
    {
        var sut = new MessaggioSmsProvider(new HttpClient());

        var act = () => sut.SendAsync("+15551234567", "hello", null!, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("options");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingApi_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new MessaggioSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions { ApiKey = "TOKEN", From = "SENDER" };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Api*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingApiKey_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new MessaggioSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*ApiKey*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingFrom_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new MessaggioSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*From*");
    }

    [Test]
    [Category("Unit")]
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
                Content = new StringContent("bad"),
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("400");
        exception.Which.Message.Should().Contain("bad");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenInvalidJson_WhenSend_ThenThrowsInvalidOperationException()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{not-json"),
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*response JSON is invalid*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingMessagesArray_WhenSend_ThenThrowsInvalidOperationException()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}"),
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*messages array*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenErrorWithTitleOnly_WhenSend_ThenThrowsWithTitle()
    {
        var handler = new Mock<HttpMessageHandler>();
        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"messages":[{"recipient":{"phone":"+15551234567"},"error":{"title":"Rejected"}}]}"""),
            });

        var sut = new MessaggioSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.messaggio.example/v1/send",
            ApiKey = "TOKEN",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+15551234567", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Rejected*");
    }
}

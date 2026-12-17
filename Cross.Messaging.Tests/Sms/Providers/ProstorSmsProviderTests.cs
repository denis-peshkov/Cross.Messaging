namespace Cross.Messaging.Tests.Sms.Providers;

public sealed class ProstorSmsProviderTests
{
    [Test]
    [Category("Unit")]
    public void GivenProvider_WhenGetProviderKind_ThenReturnsProstorSms()
    {
        var sut = new ProstorSmsProvider(new HttpClient());

        sut.GetProviderKind().Should().Be(SmsProviderEnum.ProstorSms);
    }

    [Test]
    [Category("Unit")]
    public async Task GivenLoginPasswordApiKey_WhenSendSucceeds_ThenReturnsEmptyMessageIdAndBasicAuth()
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

        var sut = new ProstorSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login:password",
            From = "SENDER",
        };

        var id = await sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        id.Should().BeEmpty();
        captured.Should().NotBeNull();
        captured!.Method.Should().Be(HttpMethod.Get);
        captured.RequestUri!.ToString().Should().Contain("phone=");
        captured.RequestUri.ToString().Should().Contain("text=hello");
        captured.RequestUri.ToString().Should().Contain("sender=SENDER");
        captured.Headers.Authorization!.Scheme.Should().Be("Basic");
        var expected = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes("login:password"));
        captured.Headers.Authorization.Parameter.Should().Be(expected);
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingApi_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new ProstorSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            ApiKey = "login:password",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Api*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenApiKeyWithoutPassword_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new ProstorSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*login:password*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenApiKeyWithEmptyPassword_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new ProstorSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login:",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*login:password*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenNullOptions_WhenSend_ThenThrowsArgumentNullException()
    {
        var sut = new ProstorSmsProvider(new HttpClient());

        var act = () => sut.SendAsync("+380501112233", "hello", null!, CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentNullException>().WithParameterName("options");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingFrom_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new ProstorSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login:password",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*From*");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenMissingApiKey_WhenSend_ThenThrowsInvalidOperationException()
    {
        var sut = new ProstorSmsProvider(new HttpClient());
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*ApiKey*");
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
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.Forbidden)
            {
                Content = new StringContent("forbidden"),
            });

        var sut = new ProstorSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login:password",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("403");
        exception.Which.Message.Should().Contain("forbidden");
    }

    [Test]
    [Category("Unit")]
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

        var sut = new ProstorSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login:password",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("502");
        exception.Which.Message.Should().EndWith("Response: ");
    }

    [Test]
    [Category("Unit")]
    public async Task GivenHttpErrorWithLongBody_WhenSend_ThenTruncatesResponse()
    {
        var longBody = new string('z', 600);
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

        var sut = new ProstorSmsProvider(new HttpClient(handler.Object));
        var options = new MessagingSmsProviderOptions
        {
            Api = "https://api.prostor.example/send",
            ApiKey = "login:password",
            From = "SENDER",
        };

        var act = () => sut.SendAsync("+380501112233", "hello", options, CancellationToken.None);

        var exception = await act.Should().ThrowAsync<InvalidOperationException>();
        exception.Which.Message.Should().Contain("...");
        exception.Which.Message.Should().NotContain(longBody);
    }
}

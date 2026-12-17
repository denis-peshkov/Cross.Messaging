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
}

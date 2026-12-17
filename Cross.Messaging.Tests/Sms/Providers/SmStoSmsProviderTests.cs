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
}

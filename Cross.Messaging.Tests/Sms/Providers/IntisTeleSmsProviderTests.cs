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
}

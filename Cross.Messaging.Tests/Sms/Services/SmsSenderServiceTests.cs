namespace Cross.Messaging.Tests.Sms.Services;

[Category("Unit")]
public sealed class SmsSenderServiceTests
{
    [Test]
    public async Task SendAsync_WhenDestinationEmpty_ThrowsArgumentException()
    {
        var sut = CreateSut(CreateOptions(), CreateProvider(SmsProviderEnum.Telnyx));

        var act = () => sut.SendAsync(" ", "hello", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("destination");
    }

    [Test]
    public async Task SendAsync_WhenBodyEmpty_ThrowsArgumentException()
    {
        var sut = CreateSut(CreateOptions(), CreateProvider(SmsProviderEnum.Telnyx));

        var act = () => sut.SendAsync("+15551234567", " ", CancellationToken.None);

        await act.Should().ThrowAsync<ArgumentException>().WithParameterName("body");
    }

    [Test]
    public async Task SendAsync_WhenCountryMapped_UsesCountryProvider()
    {
        var provider = new Mock<ISmsProvider>();
        provider.Setup(p => p.GetProviderKind()).Returns(SmsProviderEnum.Telnyx);
        provider
            .Setup(p => p.SendAsync("+380501112233", "hi", It.IsAny<MessagingSmsProviderOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("id-ua");

        var options = CreateOptions();
        options.DefaultProvider = SmsProviderEnum.ProstorSms;
        options.CountryProviders["UA"] = SmsProviderEnum.Telnyx;

        var sut = CreateSut(options, provider.Object);
        var id = await sut.SendAsync("+380501112233", "hi", CancellationToken.None);

        id.Should().Be("id-ua");
        provider.Verify(
            p => p.SendAsync("+380501112233", "hi", It.IsAny<MessagingSmsProviderOptions>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SendAsync_WhenRoDestination_UsesSmsClubProvider()
    {
        var provider = new Mock<ISmsProvider>();
        provider.Setup(p => p.GetProviderKind()).Returns(SmsProviderEnum.SMSClub);
        provider
            .Setup(p => p.SendAsync("+40721234567", "hi", It.IsAny<MessagingSmsProviderOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("id-ro");

        var options = CreateOptions();
        options.DefaultProvider = SmsProviderEnum.Telnyx;
        options.CountryProviders["RO"] = SmsProviderEnum.SMSClub;
        options.Providers[SmsProviderEnum.SMSClub] = new MessagingSmsProviderOptions
        {
            ApiKey = "TOKEN",
            From = "MySender",
        };

        var sut = CreateSut(options, provider.Object);
        var id = await sut.SendAsync("+40721234567", "hi", CancellationToken.None);

        id.Should().Be("id-ro");
        provider.Verify(
            p => p.SendAsync("+40721234567", "hi", It.IsAny<MessagingSmsProviderOptions>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SendAsync_WhenCountryNotMapped_UsesDefaultProvider()
    {
        var provider = new Mock<ISmsProvider>();
        provider.Setup(p => p.GetProviderKind()).Returns(SmsProviderEnum.Telnyx);
        provider
            .Setup(p => p.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<MessagingSmsProviderOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("id-default");

        var options = CreateOptions();
        options.DefaultProvider = SmsProviderEnum.Telnyx;
        options.CountryProviders.Clear();

        var sut = CreateSut(options, provider.Object);
        var id = await sut.SendAsync("+380501112233", "hi", CancellationToken.None);

        id.Should().Be("id-default");
    }

    [Test]
    public async Task SendAsync_WhenProviderMissing_ThrowsInvalidOperationException()
    {
        var options = CreateOptions();
        options.DefaultProvider = SmsProviderEnum.Messaggio;
        var sut = CreateSut(options);

        var act = () => sut.SendAsync("+15551234567", "hi", CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*not registered*");
    }

    private static MessagingSmsOptions CreateOptions()
    {
        return new MessagingSmsOptions
        {
            DefaultProvider = SmsProviderEnum.Telnyx,
            CountryProviders = new Dictionary<string, SmsProviderEnum>(StringComparer.OrdinalIgnoreCase)
            {
                ["RO"] = SmsProviderEnum.SMSClub,
            },
            Providers = new Dictionary<SmsProviderEnum, MessagingSmsProviderOptions>
            {
                [SmsProviderEnum.Telnyx] = new MessagingSmsProviderOptions
                {
                    ApiKey = "KEY",
                    From = "+15550001111",
                },
                [SmsProviderEnum.SMSClub] = new MessagingSmsProviderOptions
                {
                    ApiKey = "TOKEN",
                    From = "MySender",
                },
            },
        };
    }

    private static ISmsProvider CreateProvider(SmsProviderEnum providerType)
    {
        var provider = new Mock<ISmsProvider>();
        provider.Setup(p => p.GetProviderKind()).Returns(providerType);
        return provider.Object;
    }

    private static SmsSenderService CreateSut(MessagingSmsOptions options, params ISmsProvider[] providers)
    {
        var snapshot = new Mock<IOptionsSnapshot<MessagingSmsOptions>>();
        snapshot.SetupGet(o => o.Value).Returns(options);
        return new SmsSenderService(
            NullLogger<SmsSenderService>.Instance,
            snapshot.Object,
            providers);
    }
}

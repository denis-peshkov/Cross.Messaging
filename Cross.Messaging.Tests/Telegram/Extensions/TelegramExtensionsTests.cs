namespace Cross.Messaging.Tests.Telegram.Extensions;

[Category("Unit")]
public sealed class TelegramExtensionsTests
{
    private static IConfiguration BuildConfig(Action<Dictionary<string, string?>>? extra = null)
    {
        var d = new Dictionary<string, string?>
        {
            [$"{TelegramOptions.SectionName}:Api"] = "https://api.telegram.org/bot",
            [$"{TelegramOptions.SectionName}:Token"] = "123:ABC",
            [$"{TelegramOptions.SectionName}:Channels:StandardId"] = "@standard",
            [$"{TelegramOptions.SectionName}:Channels:CorporateId"] = "@corporate",
        };
        extra?.Invoke(d);
        return new ConfigurationBuilder().AddInMemoryCollection(d).Build();
    }

    [Test]
    public void AddTelegramSender_ShouldRegisterServiceAndBindOptions()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        var returned = services.AddTelegramSender(BuildConfig());
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<TelegramOptions>>().Value;
        var sender = provider.GetRequiredService<ITelegramSenderService>();

        returned.Should().BeSameAs(services);
        options.Api.Should().Be("https://api.telegram.org/bot");
        options.Token.Should().Be("123:ABC");
        options.Channels.Should().NotBeNull();
        options.Channels.StandardId.Should().Be("@standard");
        options.Channels.CorporateId.Should().Be("@corporate");
        sender.Should().BeOfType<TelegramSenderService>();
    }
}

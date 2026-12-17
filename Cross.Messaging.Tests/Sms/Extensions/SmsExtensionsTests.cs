namespace Cross.Messaging.Tests.Sms.Extensions;

[Category("Unit")]
public sealed class SmsExtensionsTests
{
    private static IConfiguration BuildConfig(Action<Dictionary<string, string?>>? extra = null)
    {
        var d = new Dictionary<string, string?>
        {
            [$"{MessagingSmsOptions.SectionName}:DefaultProvider"] = "Telnyx",
            [$"{MessagingSmsOptions.SectionName}:CountryProviders:RO"] = "SmsClub",
            [$"{MessagingSmsOptions.SectionName}:Providers:Telnyx:ApiKey"] = "KEY",
            [$"{MessagingSmsOptions.SectionName}:Providers:Telnyx:From"] = "+15551234567",
            [$"{MessagingSmsOptions.SectionName}:Providers:Telnyx:MessagingProfileId"] = "",
            [$"{MessagingSmsOptions.SectionName}:Providers:SmsClub:ApiKey"] = "TOKEN",
            [$"{MessagingSmsOptions.SectionName}:Providers:SmsClub:From"] = "MySender",
        };
        extra?.Invoke(d);
        return new ConfigurationBuilder().AddInMemoryCollection(d).Build();
    }

    [Test]
    public void AddSmsSender_ShouldRegisterServiceAndBindOptions()
    {
        var services = new ServiceCollection();
        var config = BuildConfig();

        var returned = services.AddSmsSender(config);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<MessagingSmsOptions>>().Value;
        var senderDescriptor = services.FirstOrDefault(x => x.ServiceType == typeof(ISmsSenderService));

        returned.Should().BeSameAs(services);
        options.DefaultProvider.Should().Be(SmsProviderEnum.Telnyx);
        options.CountryProviders.Should().ContainKey("RO").WhoseValue.Should().Be(SmsProviderEnum.SMSClub);
        options.CountryProviders.Should().HaveCount(1);
        options.Providers.Should().ContainKey(SmsProviderEnum.Telnyx);
        options.Providers[SmsProviderEnum.Telnyx].ApiKey.Should().Be("KEY");
        options.Providers[SmsProviderEnum.Telnyx].From.Should().Be("+15551234567");
        options.Providers.Should().ContainKey(SmsProviderEnum.SMSClub);
        options.Providers[SmsProviderEnum.SMSClub].ApiKey.Should().Be("TOKEN");
        options.Providers[SmsProviderEnum.SMSClub].From.Should().Be("MySender");
        senderDescriptor.Should().NotBeNull();
        senderDescriptor!.ImplementationType.Should().Be(typeof(SmsSenderService));
    }

    [Test]
    public void AddSmsSender_ShouldRegisterSmsSenderAsScoped()
    {
        var services = new ServiceCollection();
        services.AddSmsSender(BuildConfig());

        var descriptor = services.Single(s => s.ServiceType == typeof(ISmsSenderService));
        descriptor.Lifetime.Should().Be(ServiceLifetime.Scoped);
    }

    [Test]
    public void AddSmsSender_CalledTwice_ShouldNotDuplicateRegistration()
    {
        var services = new ServiceCollection();
        var config = BuildConfig();

        services.AddSmsSender(config);
        services.AddSmsSender(config);

        services.Count(s => s.ServiceType == typeof(ISmsSenderService)).Should().Be(1);
    }

    [Test]
    public void AddSmsSender_ShouldResolveSenderWithinScope()
    {
        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(BuildConfig());

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISmsSenderService>();

        sender.Should().BeOfType<SmsSenderService>();
    }

    [Test]
    public void AddSmsSender_ShouldRegisterReferencedProvidersWithSettings()
    {
        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(BuildConfig());

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var smsProviders = scope.ServiceProvider.GetServices<ISmsProvider>().ToList();

        smsProviders.Select(p => p.GetProviderKind()).Should().BeEquivalentTo(new[]
        {
            SmsProviderEnum.Telnyx,
            SmsProviderEnum.SMSClub,
        });
    }

    [Test]
    public void AddSmsSender_WhenOnlyTelnyxReferenced_ShouldNotRegisterSmsClub()
    {
        var config = BuildConfig(d =>
        {
            d.Remove($"{MessagingSmsOptions.SectionName}:CountryProviders:RO");
        });

        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var smsProviders = scope.ServiceProvider.GetServices<ISmsProvider>().ToList();

        smsProviders.Should().ContainSingle();
        smsProviders[0].GetProviderKind().Should().Be(SmsProviderEnum.Telnyx);
        services.Any(s => s.ServiceType == typeof(SMSClubSmsProvider)).Should().BeFalse();
    }

    [Test]
    public void AddSmsSender_WhenOnlySmsClubReferenced_ShouldNotRegisterTelnyx()
    {
        var config = BuildConfig(d =>
        {
            d[$"{MessagingSmsOptions.SectionName}:DefaultProvider"] = "SmsClub";
            d.Remove($"{MessagingSmsOptions.SectionName}:CountryProviders:RO");
        });

        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var smsProviders = scope.ServiceProvider.GetServices<ISmsProvider>().ToList();

        smsProviders.Should().ContainSingle();
        smsProviders[0].GetProviderKind().Should().Be(SmsProviderEnum.SMSClub);
        services.Any(s => s.ServiceType == typeof(TelnyxSmsProvider)).Should().BeFalse();
    }

    [Test]
    public void AddSmsSender_WhenReferencedButMissingProvidersSettings_ShouldNotRegister()
    {
        var config = BuildConfig(d =>
        {
            var keys = d.Keys.Where(k => k.Contains(":Providers:SmsClub:", StringComparison.Ordinal)).ToList();
            foreach (var key in keys)
            {
                d.Remove(key);
            }
        });

        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var smsProviders = scope.ServiceProvider.GetServices<ISmsProvider>().ToList();

        smsProviders.Should().ContainSingle();
        smsProviders[0].GetProviderKind().Should().Be(SmsProviderEnum.Telnyx);
        services.Any(s => s.ServiceType == typeof(SMSClubSmsProvider)).Should().BeFalse();
    }

    [Test]
    public void AddSmsSender_WhenOnlyInProviders_ShouldNotRegisterUnreferenced()
    {
        var config = BuildConfig(d =>
        {
            d.Remove($"{MessagingSmsOptions.SectionName}:CountryProviders:RO");
        });

        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var smsProviders = scope.ServiceProvider.GetServices<ISmsProvider>().ToList();

        smsProviders.Should().ContainSingle();
        smsProviders[0].GetProviderKind().Should().Be(SmsProviderEnum.Telnyx);
        services.Any(s => s.ServiceType == typeof(SMSClubSmsProvider)).Should().BeFalse();
    }

    [Test]
    public void GivenLegacyProvidersConfigured_WhenAddSmsSender_ThenRegistersAllReferencedProviders()
    {
        var config = BuildConfig(d =>
        {
            d[$"{MessagingSmsOptions.SectionName}:DefaultProvider"] = "ProstorSms";
            d[$"{MessagingSmsOptions.SectionName}:CountryProviders:UA"] = "SMSto";
            d[$"{MessagingSmsOptions.SectionName}:CountryProviders:IT"] = "Messaggio";
            d[$"{MessagingSmsOptions.SectionName}:CountryProviders:KZ"] = "IntisTele";
            d[$"{MessagingSmsOptions.SectionName}:Providers:ProstorSms:Api"] = "https://prostor.example/send";
            d[$"{MessagingSmsOptions.SectionName}:Providers:ProstorSms:ApiKey"] = "login:password";
            d[$"{MessagingSmsOptions.SectionName}:Providers:ProstorSms:From"] = "SENDER";
            d[$"{MessagingSmsOptions.SectionName}:Providers:SMSto:Api"] = "https://smsto.example/send";
            d[$"{MessagingSmsOptions.SectionName}:Providers:SMSto:ApiKey"] = "KEY";
            d[$"{MessagingSmsOptions.SectionName}:Providers:SMSto:From"] = "SENDER";
            d[$"{MessagingSmsOptions.SectionName}:Providers:Messaggio:Api"] = "https://messaggio.example/send";
            d[$"{MessagingSmsOptions.SectionName}:Providers:Messaggio:ApiKey"] = "TOKEN";
            d[$"{MessagingSmsOptions.SectionName}:Providers:Messaggio:From"] = "SENDER";
            d[$"{MessagingSmsOptions.SectionName}:Providers:IntisTele:Api"] = "https://intistele.example/send";
            d[$"{MessagingSmsOptions.SectionName}:Providers:IntisTele:ApiKey"] = "basic";
            d[$"{MessagingSmsOptions.SectionName}:Providers:IntisTele:From"] = "SENDER";
        });

        var services = new ServiceCollection();
        services.AddOptions();
        services.AddSingleton<ILogger<SmsSenderService>>(NullLogger<SmsSenderService>.Instance);
        services.AddSmsSender(config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var kinds = scope.ServiceProvider.GetServices<ISmsProvider>().Select(p => p.GetProviderKind()).ToList();

        kinds.Should().BeEquivalentTo(new[]
        {
            SmsProviderEnum.SMSClub,
            SmsProviderEnum.ProstorSms,
            SmsProviderEnum.SMSto,
            SmsProviderEnum.Messaggio,
            SmsProviderEnum.IntisTele,
        });
    }
}

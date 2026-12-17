namespace Cross.Messaging.Sms.Extensions;

/// <summary>
/// Dependency injection extensions for SMS messaging services.
/// </summary>
public static class SmsExtensions
{
    /// <summary>
    /// Registers SMS sender services and binds <see cref="MessagingSmsOptions" />.
    /// Registers a provider only when it is referenced by <c>DefaultProvider</c> or
    /// <c>CountryProviders</c> and also has settings under <c>MessagingSms:Providers</c>.
    /// Those references are evaluated once at startup; if a configuration reload later
    /// points to a provider that was not registered then, restart the application.
    /// </summary>
    /// <param name="services">Application service collection.</param>
    /// <param name="configuration">Application configuration source.</param>
    /// <returns>The same <paramref name="services" /> instance for chaining.</returns>
    public static IServiceCollection AddSmsSender(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(MessagingSmsOptions.SectionName);
        services.Configure<MessagingSmsOptions>(section);

        if (HasConfiguredProvider(section, SmsProviderEnum.Telnyx))
        {
            services.AddHttpClient<TelnyxSmsProvider>(client =>
            {
                client.BaseAddress = new Uri("https://api.telnyx.com/");
            });
            services.TryAddEnumerable(ServiceDescriptor.Scoped<ISmsProvider, TelnyxSmsProvider>(sp =>
                sp.GetRequiredService<TelnyxSmsProvider>()));
        }

        if (HasConfiguredProvider(section, SmsProviderEnum.SMSClub))
        {
            services.AddHttpClient<SMSClubSmsProvider>(client =>
            {
                client.BaseAddress = new Uri("https://im.smsclub.mobi/");
            });
            services.TryAddEnumerable(ServiceDescriptor.Scoped<ISmsProvider, SMSClubSmsProvider>(sp =>
                sp.GetRequiredService<SMSClubSmsProvider>()));
        }

        if (HasConfiguredProvider(section, SmsProviderEnum.ProstorSms))
        {
            services.AddHttpClient<ProstorSmsProvider>();
            services.TryAddEnumerable(ServiceDescriptor.Scoped<ISmsProvider, ProstorSmsProvider>(sp =>
                sp.GetRequiredService<ProstorSmsProvider>()));
        }

        if (HasConfiguredProvider(section, SmsProviderEnum.SMSto))
        {
            services.AddHttpClient<SMStoSmsProvider>();
            services.TryAddEnumerable(ServiceDescriptor.Scoped<ISmsProvider, SMStoSmsProvider>(sp =>
                sp.GetRequiredService<SMStoSmsProvider>()));
        }

        if (HasConfiguredProvider(section, SmsProviderEnum.Messaggio))
        {
            services.AddHttpClient<MessaggioSmsProvider>();
            services.TryAddEnumerable(ServiceDescriptor.Scoped<ISmsProvider, MessaggioSmsProvider>(sp =>
                sp.GetRequiredService<MessaggioSmsProvider>()));
        }

        if (HasConfiguredProvider(section, SmsProviderEnum.IntisTele))
        {
            services.AddHttpClient<IntisTeleSmsProvider>();
            services.TryAddEnumerable(ServiceDescriptor.Scoped<ISmsProvider, IntisTeleSmsProvider>(sp =>
                sp.GetRequiredService<IntisTeleSmsProvider>()));
        }

        services.TryAddScoped<ISmsSenderService, SmsSenderService>();

        return services;
    }

    private static bool HasConfiguredProvider(IConfigurationSection section, SmsProviderEnum providerType)
    {
        if (!IsReferencedProvider(section, providerType))
        {
            return false;
        }

        var providersSection = section.GetSection(nameof(MessagingSmsOptions.Providers));
        foreach (var child in providersSection.GetChildren())
        {
            if (Enum.TryParse(child.Key, ignoreCase: true, out SmsProviderEnum key) && key == providerType)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsReferencedProvider(IConfigurationSection section, SmsProviderEnum providerType)
    {
        if (Enum.TryParse(section[nameof(MessagingSmsOptions.DefaultProvider)], ignoreCase: true, out SmsProviderEnum defaultProvider) &&
            defaultProvider == providerType)
        {
            return true;
        }

        var countryProvidersSection = section.GetSection(nameof(MessagingSmsOptions.CountryProviders));
        foreach (var child in countryProvidersSection.GetChildren())
        {
            if (Enum.TryParse(child.Value, ignoreCase: true, out SmsProviderEnum referenced) &&
                referenced == providerType)
            {
                return true;
            }
        }

        return false;
    }
}

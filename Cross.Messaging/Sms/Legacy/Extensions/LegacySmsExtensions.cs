namespace Cross.Messaging.Sms.Legacy.Extensions;

using Cross.Messaging.Sms.Legacy.Providers;
using Microsoft.Extensions.DependencyInjection.Extensions;

/// <summary>
/// DI registration for legacy SMS providers (Prostor, SmsTo, Messaggio, Intistele).
/// </summary>
public static class LegacySmsExtensions
{
    public static IServiceCollection AddLegacySmsProviders(this IServiceCollection services)
    {
        services.AddHttpClient<ProstorSmsProvider>();
        services.AddHttpClient<SmsToSmsProvider>();
        services.AddHttpClient<MessaggioSmsProvider>();
        services.AddHttpClient<IntisteleSmsProvider>();

        services.TryAddEnumerable(ServiceDescriptor.Scoped<ILegacySmsProvider, ProstorSmsProvider>(sp => sp.GetRequiredService<ProstorSmsProvider>()));
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ILegacySmsProvider, SmsToSmsProvider>(sp => sp.GetRequiredService<SmsToSmsProvider>()));
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ILegacySmsProvider, MessaggioSmsProvider>(sp => sp.GetRequiredService<MessaggioSmsProvider>()));
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ILegacySmsProvider, IntisteleSmsProvider>(sp => sp.GetRequiredService<IntisteleSmsProvider>()));

        return services;
    }
}

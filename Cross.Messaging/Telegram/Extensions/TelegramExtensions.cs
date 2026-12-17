namespace Cross.Messaging.Telegram.Extensions;

/// <summary>
/// DI registration for Telegram sender.
/// </summary>
public static class TelegramExtensions
{
    /// <summary>
    /// Registers Telegram sender services and binds <see cref="TelegramOptions" />.
    /// </summary>
    /// <param name="services">Application service collection.</param>
    /// <param name="configuration">Application configuration source.</param>
    /// <returns>The same <paramref name="services" /> instance for chaining.</returns>
    public static IServiceCollection AddTelegramSender(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TelegramOptions>(configuration.GetSection(TelegramOptions.SectionName));
        services.TryAddScoped<ITelegramSenderService, TelegramSenderService>();

        return services;
    }
}

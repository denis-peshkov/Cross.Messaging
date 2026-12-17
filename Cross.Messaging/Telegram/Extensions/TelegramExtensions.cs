namespace Cross.Messaging.Telegram.Extensions;

/// <summary>
/// DI registration for Telegram sender.
/// </summary>
public static class TelegramExtensions
{
    public static IServiceCollection AddTelegramSender(this IServiceCollection services)
    {
        services.TryAddSingleton<ITelegramSenderService, TelegramSenderService>();
        return services;
    }
}

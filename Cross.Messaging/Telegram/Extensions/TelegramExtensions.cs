namespace Cross.Messaging.Telegram.Extensions;

using Cross.Messaging.Telegram.Services;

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

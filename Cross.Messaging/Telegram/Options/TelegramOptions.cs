namespace Cross.Messaging.Telegram.Options;

public class TelegramOptions
{
    /// <summary>
    /// Configuration section name for binding Telegram settings.
    /// </summary>
    public const string SectionName = "MessagingTelegram";

    public string Api { get; set; }

    public string Token { get; set; }

    public TelegramChannel Channels { get; set; }
}

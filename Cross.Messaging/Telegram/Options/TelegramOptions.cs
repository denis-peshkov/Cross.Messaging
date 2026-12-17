namespace Cross.Messaging.Telegram.Options;

public class TelegramOptions
{
    public string Api { get; set; }

    public string Token { get; set; }

    public TelegramChannel Channels { get; set; }
}

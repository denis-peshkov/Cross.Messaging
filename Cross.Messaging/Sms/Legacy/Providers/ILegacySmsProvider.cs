namespace Cross.Messaging.Sms.Legacy.Providers;

public interface ILegacySmsProvider
{
    SmsProviderEnum GetProviderType();

    ProviderOptions ProviderOptions { get; set; }

    Task SendAsync(string fromUserName, string phone, string message);
}

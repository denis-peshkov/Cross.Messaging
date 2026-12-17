namespace Cross.Messaging.Sms.Legacy.Providers;

public abstract class LegacySmsProviderBase : ILegacySmsProvider
{
    protected readonly HttpClient InternalHttpClient;

    protected LegacySmsProviderBase(HttpClient httpClient)
    {
        InternalHttpClient = httpClient;
    }

    public abstract SmsProviderEnum GetProviderType();

    public ProviderOptions ProviderOptions { get; set; }

    public abstract Task SendAsync(string fromUserName, string phone, string message);
}

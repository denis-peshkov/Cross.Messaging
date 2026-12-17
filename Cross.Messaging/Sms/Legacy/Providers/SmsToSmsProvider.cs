namespace Cross.Messaging.Sms.Legacy.Providers;

public class SmsToSmsProvider : LegacySmsProviderBase
{
    public SmsToSmsProvider(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public override SmsProviderEnum GetProviderType() => SmsProviderEnum.SmsTo;

    public override async Task SendAsync(string fromUserName, string phone, string message)
    {
        // Создание URL с параметрами.
        var url = ProviderOptions.Api + "?api_key=" + ProviderOptions.Login + "&message=" + message + "&to=" + phone + "&sender_id=" + fromUserName;

        // Отправление запроса.
        await InternalHttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
    }
}

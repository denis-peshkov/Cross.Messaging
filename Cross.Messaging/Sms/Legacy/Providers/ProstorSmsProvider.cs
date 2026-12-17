namespace Cross.Messaging.Sms.Legacy.Providers;

public class ProstorSmsProvider : LegacySmsProviderBase
{
    public ProstorSmsProvider(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public override SmsProviderEnum GetProviderType() => SmsProviderEnum.ProstorSms;

    public override async Task SendAsync(string fromUserName, string phone, string message)
    {
        var validMessage = Uri.EscapeDataString(message);

        // Создание URL с параметрами.
        var url = ProviderOptions.Api + "?phone=" + phone + "&text=" + validMessage + "&sender=" + fromUserName;

        // Передача авторизации в заголовок.
        var encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(ProviderOptions.Login + ":"));
        InternalHttpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + encoded);

        // Отправление запроса.
        await InternalHttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
    }
}

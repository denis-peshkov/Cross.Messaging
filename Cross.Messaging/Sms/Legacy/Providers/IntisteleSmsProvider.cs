namespace Cross.Messaging.Sms.Legacy.Providers;

public class IntisteleSmsProvider : LegacySmsProviderBase
{
    public IntisteleSmsProvider(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public override SmsProviderEnum GetProviderType() => SmsProviderEnum.Intistele;

    public override async Task SendAsync(string fromUserName, string phone, string message)
    {
        // Создание тела.
        var bodyData = $"{{ \"destination\": \"{phone}\", \"originator\": \"{fromUserName}\", \"text\": \"{message}\", \"time_to_send\": \"\", \"validity_period\": 0, \"callback_url\": \"\", \"use_local_time\": false}}";

        var content = new StringContent(bodyData, Encoding.UTF8, "application/json");

        // Передача авторизации в заголовок.
        InternalHttpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + ProviderOptions.Login);

        // Отправление запроса.
        await InternalHttpClient.PostAsync(ProviderOptions.Api, content).ConfigureAwait(false);
    }
}

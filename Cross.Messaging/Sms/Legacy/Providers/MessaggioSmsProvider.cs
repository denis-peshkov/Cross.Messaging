namespace Cross.Messaging.Sms.Legacy.Providers;

public class MessaggioSmsProvider : LegacySmsProviderBase
{
    public MessaggioSmsProvider(HttpClient httpClient)
        : base(httpClient)
    {
    }

    public override SmsProviderEnum GetProviderType() => SmsProviderEnum.Messaggio;

    public override async Task SendAsync(string fromUserName, string phone, string message)
    {
        // Создание тела.
        var bodyData = $"{{ \"recipients\": [ {{ \"phone\": \"{phone}\" }} ],\n \"channels\": [ \"sms\" ],\n \"sms\": \"from\": \"{fromUserName}\",\n \"content\": [ {{ \"type\": \"text\",\n \"text\": \"{message}\" }} ] }}";
        var content = new StringContent(bodyData, Encoding.UTF8, "application/json");

        // Передача авторизации в заголовок.
        InternalHttpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + ProviderOptions.Login);

        // Отправление запроса.
        await InternalHttpClient.PostAsync(ProviderOptions.Api, content).ConfigureAwait(false);
    }
}

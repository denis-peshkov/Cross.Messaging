namespace Cross.Messaging.Telegram.Services;

/// <summary>
/// Инициализация экземпляра <см. cref="TelegramSenderService" /> ссылкой на экземпляр <см. cref="ITelegramSenderService" />.
/// </summary>
public class TelegramSenderService : ITelegramSenderService
{
    private readonly ILogger _logger;

    private HttpClient HttpClient { get; }

    public TelegramSenderService(ILogger<TelegramSenderService> logger)
    {
        _logger = logger;
        HttpClient = new HttpClient();
    }

    public async Task<int> PublishToTelegramChannel(TelegramOptions options, string channelId, string post, string picture)
    {
        var result = 2;

        if (!await SendAsync(options, DataTypeEnum.Picture, picture, channelId).ConfigureAwait(false))
        {
            result = !await SendAsync(options, DataTypeEnum.Message, post, channelId).ConfigureAwait(false) ? 1 : 0;
        }

        return result;
    }

    public async Task<bool> SendMessage(TelegramOptions options, string msg, string channelId) => await SendAsync(options, DataTypeEnum.Message, msg, channelId).ConfigureAwait(false);

    public async Task<bool> SendPicture(TelegramOptions options, string picture, string channelId) => await SendAsync(options, DataTypeEnum.Picture, picture, channelId).ConfigureAwait(false);

    public async Task SendData(TelegramOptions options, DataTypeEnum dataType, string channelId, string message) => await SendAsync(options, dataType, message, channelId).ConfigureAwait(false);

    public async Task<bool> SendAsync(TelegramOptions options, DataTypeEnum dataType, string data, string channelId)
    {
        var result = false;

        try
        {
            data = WebUtility.UrlEncode(data);
            switch (dataType)
            {
                case DataTypeEnum.Message:
                    {
                        var messages = SplitToLines(data, "%0A", 15000);
                        foreach (var message in messages)
                        {
                            var response = await HttpClient.GetAsync($"{options.Api}{options.Token}/sendMessage?chat_id={channelId}&text={message}&parse_mode=HTML&disable_web_page_preview=true", HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                            if (response.StatusCode != HttpStatusCode.OK)
                            {
                                var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                                throw new Exception($"Не удалось отправить сообщение в Telegram. Ответ от Telegram API: {responseBody}. Сообщение: {message}");
                            }
                        }

                        result = true;
                        break;
                    }
                case DataTypeEnum.Picture:
                    {
                        var response = await HttpClient.GetAsync($"{options.Api}{options.Token}/sendPhoto?chat_id={channelId}&photo={data}", HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                        if (response.StatusCode != HttpStatusCode.OK)
                        {
                            var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                            throw new Exception($"Не удалось отправить картинку в Telegram. Ответ от Telegram API: {responseBody}. Картинка: {data}");
                        }

                        result = true;
                        break;
                    }
            }
        }
        catch (Exception ex)
        {
            var errorMessage = ex.Message;
            _logger.LogError("{ErrorMessage}", errorMessage);
        }

        return result;
    }

    /// <summary>
    /// Метод разбивает строку на массивы строк.
    /// <param name="stringToSplit">Строка.</param>
    /// <param name="separator">Разделитель строки, по которому необходимо разделить строку.</param>
    /// <param name="maximumLineLength">Максимальная длина строки, по достижению которой, необходимо строку разделять.</param>
    /// </summary>
    /// <returns>Массив строк.</returns>
    private static IEnumerable<string> SplitToLines(string stringToSplit, string separator, int maximumLineLength)
    {
        var lines = new List<string>();
        if (maximumLineLength >= stringToSplit.Length)
        {
            lines.Add(stringToSplit);
        }
        else
        {
            var strings = stringToSplit.Split(separator);
            var line = string.Empty;
            for (var i = 0; i < strings.Length; i++)
            {
                var lastIteration = i == strings.Length - 1;
                var stringItem = strings[i];
                if (maximumLineLength > line.Length + stringItem.Length)
                {
                    line += separator + stringItem;
                    if (lastIteration)
                    {
                        lines.Add(line);
                    }
                }
                else
                {
                    var suffix = string.Empty;
                    if (!lastIteration && !line.EndsWith(separator, StringComparison.OrdinalIgnoreCase))
                    {
                        suffix = "\n...";
                    }

                    lines.Add(line + suffix);
                    line = string.Empty;
                }
            }
        }

        return lines;
    }
}

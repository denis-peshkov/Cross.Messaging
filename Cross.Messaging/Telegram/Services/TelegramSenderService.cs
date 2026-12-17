namespace Cross.Messaging.Telegram.Services;

/// <summary>
/// Telegram Bot API sender. Options come from <see cref="TelegramOptions" /> via DI.
/// </summary>
public class TelegramSenderService : ITelegramSenderService
{
    private readonly ILogger _logger;
    private readonly TelegramOptions _options;

    private HttpClient HttpClient { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TelegramSenderService" /> class.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    /// <param name="options">Bound Telegram configuration snapshot.</param>
    public TelegramSenderService(
        ILogger<TelegramSenderService> logger,
        IOptionsSnapshot<TelegramOptions> options)
        : this(logger, options, new HttpClient())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TelegramSenderService" /> class with an injected HTTP client.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    /// <param name="options">Bound Telegram configuration snapshot.</param>
    /// <param name="httpClient">HTTP client used to call Telegram Bot API.</param>
    public TelegramSenderService(
        ILogger<TelegramSenderService> logger,
        IOptionsSnapshot<TelegramOptions> options,
        HttpClient httpClient)
    {
        _logger = logger;
        _options = options.Value;
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <inheritdoc />
    public async Task<int> PublishToTelegramChannel(string channelId, string post, string picture)
    {
        // Order: picture then message. Codes: 0 both · 1 only image · 2 nothing.
        var pictureSent = await SendAsync(DataTypeEnum.Picture, picture, channelId).ConfigureAwait(false);
        var messageSent = await SendAsync(DataTypeEnum.Message, post, channelId).ConfigureAwait(false);

        if (pictureSent && messageSent)
        {
            return 0;
        }

        return pictureSent ? 1 : 2;
    }

    /// <inheritdoc />
    public async Task<bool> SendMessage(string msg, string channelId) =>
        await SendAsync(DataTypeEnum.Message, msg, channelId).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> SendPicture(string picture, string channelId) =>
        await SendAsync(DataTypeEnum.Picture, picture, channelId).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task SendData(DataTypeEnum dataType, string channelId, string data) =>
        await SendAsync(dataType, data, channelId).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> SendAsync(DataTypeEnum dataType, string data, string channelId)
    {
        var result = false;

        try
        {
            if (string.IsNullOrWhiteSpace(_options.Api))
            {
                throw new InvalidOperationException("MessagingTelegram:Api is required.");
            }

            if (string.IsNullOrWhiteSpace(_options.Token))
            {
                throw new InvalidOperationException("MessagingTelegram:Token is required.");
            }

            data = WebUtility.UrlEncode(data);
            switch (dataType)
            {
                case DataTypeEnum.Message:
                    {
                        var messages = SplitToLines(data, "%0A", 15000);
                        foreach (var message in messages)
                        {
                            var response = await HttpClient.GetAsync(
                                $"{_options.Api}{_options.Token}/sendMessage?chat_id={channelId}&text={message}&parse_mode=HTML&disable_web_page_preview=true",
                                HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                            if (response.StatusCode != HttpStatusCode.OK)
                            {
                                var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                                throw new Exception($"Failed to send message to Telegram. Telegram API response: {responseBody}. Message: {message}");
                            }
                        }

                        result = true;
                        break;
                    }

                case DataTypeEnum.Picture:
                    {
                        var response = await HttpClient.GetAsync(
                            $"{_options.Api}{_options.Token}/sendPhoto?chat_id={channelId}&photo={data}",
                            HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                        if (response.StatusCode != HttpStatusCode.OK)
                        {
                            var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                            throw new Exception($"Failed to send picture to Telegram. Telegram API response: {responseBody}. Picture: {data}");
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
    /// Splits a string into an array of lines.
    /// </summary>
    /// <param name="stringToSplit">Source string.</param>
    /// <param name="separator">Separator used to split the string.</param>
    /// <param name="maximumLineLength">Maximum line length; the string is split when this length is reached.</param>
    /// <returns>Array of lines.</returns>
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

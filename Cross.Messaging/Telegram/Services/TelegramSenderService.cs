namespace Cross.Messaging.Telegram.Services;

/// <summary>
/// Telegram Bot API sender. Options come from <see cref="TelegramOptions" /> via DI.
/// </summary>
public class TelegramSenderService : ITelegramSenderService
{
    /// <summary>
    /// Bot API limit for <c>sendMessage</c> / <c>editMessageText</c> text length (UTF-16 code units).
    /// </summary>
    internal const int MaxMessageTextLength = 4096;

    /// <summary>
    /// Placeholder created via <c>sendMessage</c> before <c>editMessageText</c> for oversized payloads.
    /// </summary>
    internal const string MessageTemplateText = "…";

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

            switch (dataType)
            {
                case DataTypeEnum.Message:
                    await SendTextMessagesAsync(data ?? string.Empty, channelId).ConfigureAwait(false);
                    result = true;
                    break;

                case DataTypeEnum.Picture:
                    {
                        var encoded = WebUtility.UrlEncode(data);
                        var response = await HttpClient.GetAsync(
                            $"{_options.Api}{_options.Token}/sendPhoto?chat_id={channelId}&photo={encoded}",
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
    /// Sends decoded text in ≤4096 chunks. Short single-chunk text uses <c>sendMessage</c>;
    /// oversized text creates a template message first, then fills each chunk via <c>editMessageText</c>
    /// (create vs edit behave differently for HTML / length edge cases).
    /// </summary>
    private async Task SendTextMessagesAsync(string text, string channelId)
    {
        var chunks = SplitMessageText(text, MaxMessageTextLength).ToList();
        if (chunks.Count == 0)
        {
            chunks.Add(string.Empty);
        }

        // Oversized payloads: create stub via sendMessage, then editMessageText (HTML/length differ on create vs edit).
        var useTemplateThenEdit = chunks.Count > 1;

        foreach (var chunk in chunks)
        {
            if (useTemplateThenEdit)
            {
                var messageId = await CreateMessageTemplateAsync(channelId).ConfigureAwait(false);
                await EditMessageTextAsync(channelId, messageId, chunk).ConfigureAwait(false);
            }
            else
            {
                await SendMessageDirectAsync(channelId, chunk).ConfigureAwait(false);
            }
        }
    }

    private async Task SendMessageDirectAsync(string channelId, string text)
    {
        var encoded = WebUtility.UrlEncode(text);
        var response = await HttpClient.GetAsync(
            $"{_options.Api}{_options.Token}/sendMessage?chat_id={channelId}&text={encoded}&parse_mode=HTML&disable_web_page_preview=true",
            HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            throw new Exception($"Failed to send message to Telegram. Telegram API response: {responseBody}. Message: {text}");
        }
    }

    private async Task<long> CreateMessageTemplateAsync(string channelId)
    {
        var encoded = WebUtility.UrlEncode(MessageTemplateText);
        var response = await HttpClient.GetAsync(
            $"{_options.Api}{_options.Token}/sendMessage?chat_id={channelId}&text={encoded}&parse_mode=HTML&disable_web_page_preview=true",
            HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            throw new Exception($"Failed to create Telegram message template. Telegram API response: {responseBody}");
        }

        return ParseMessageId(responseBody);
    }

    private async Task EditMessageTextAsync(string channelId, long messageId, string text)
    {
        var encoded = WebUtility.UrlEncode(text);
        var response = await HttpClient.GetAsync(
            $"{_options.Api}{_options.Token}/editMessageText?chat_id={channelId}&message_id={messageId}&text={encoded}&parse_mode=HTML&disable_web_page_preview=true",
            HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            throw new Exception($"Failed to edit Telegram message. Telegram API response: {responseBody}. Message id: {messageId}");
        }
    }

    private static long ParseMessageId(string responseBody)
    {
        try
        {
            using var document = JsonDocument.Parse(responseBody);
            if (document.RootElement.TryGetProperty("result", out var result) &&
                result.TryGetProperty("message_id", out var messageIdElement) &&
                messageIdElement.TryGetInt64(out var messageId))
            {
                return messageId;
            }
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Telegram sendMessage succeeded but response JSON is invalid.", ex);
        }

        throw new InvalidOperationException("Telegram sendMessage succeeded but message_id is missing.");
    }

    /// <summary>
    /// Splits decoded text into chunks of at most <paramref name="maximumLength"/> characters,
    /// preferring newline then whitespace boundaries; never drops overflow segments.
    /// </summary>
    internal static IReadOnlyList<string> SplitMessageText(string text, int maximumLength)
    {
        if (maximumLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumLength));
        }

        if (string.IsNullOrEmpty(text))
        {
            return Array.Empty<string>();
        }

        if (text.Length <= maximumLength)
        {
            return new[] { text };
        }

        var chunks = new List<string>();
        var remaining = text;
        while (remaining.Length > 0)
        {
            if (remaining.Length <= maximumLength)
            {
                chunks.Add(remaining);
                break;
            }

            var window = remaining.Substring(0, maximumLength);
            var splitAt = window.LastIndexOf('\n');
            if (splitAt <= 0)
            {
                splitAt = window.LastIndexOfAny(new[] { ' ', '\t', '\r' });
            }

            if (splitAt <= 0)
            {
                splitAt = maximumLength;
            }

            chunks.Add(remaining.Substring(0, splitAt));
            remaining = remaining.Substring(splitAt);
            if (splitAt < maximumLength)
            {
                remaining = remaining.TrimStart('\n', '\r', ' ', '\t');
            }
        }

        return chunks;
    }
}

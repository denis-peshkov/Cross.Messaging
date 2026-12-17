namespace Cross.Messaging.Sms.Providers;

/// <summary>
/// IntisTele HTTP API SMS provider.
/// </summary>
public sealed class IntisTeleSmsProvider : ISmsProvider
{
    /// <inheritdoc />
    public SmsProviderEnum GetProviderKind() => SmsProviderEnum.IntisTele;

    /// <inheritdoc />
    public async Task<string> SendAsync(
        string destination,
        string body,
        MessagingSmsProviderOptions options,
        CancellationToken cancellationToken)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        if (string.IsNullOrWhiteSpace(options.Api))
        {
            throw new InvalidOperationException("IntisTele Api is required.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("IntisTele ApiKey is required.");
        }

        if (string.IsNullOrWhiteSpace(options.From))
        {
            throw new InvalidOperationException("IntisTele From (originator) is required.");
        }

        var payload = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["destination"] = destination,
            ["originator"] = options.From,
            ["text"] = body,
            ["time_to_send"] = string.Empty,
            ["validity_period"] = 0,
            ["callback_url"] = string.Empty,
            ["use_local_time"] = false,
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, options.Api)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"),
        };
        // ApiKey holds the Basic credential token (same as legacy Login).
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", options.ApiKey);

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"IntisTele SMS send failed with status {(int)response.StatusCode} ({response.StatusCode}). Response: {Truncate(responseBody)}");
        }

        return string.Empty;
    }

    private const int MaxErrorResponseLength = 512;

    private static string Truncate(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Length <= MaxErrorResponseLength
            ? value
            : value.Substring(0, MaxErrorResponseLength) + "...";
    }

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="IntisTeleSmsProvider" /> class.
    /// </summary>
    /// <param name="httpClient">HTTP client used to call IntisTele API.</param>
    public IntisTeleSmsProvider(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }
}

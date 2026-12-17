namespace Cross.Messaging.Sms.Providers;

/// <summary>
/// SMS.to HTTP API provider.
/// </summary>
public sealed class SMStoSmsProvider : ISmsProvider
{
    /// <inheritdoc />
    public SmsProviderEnum GetProviderKind() => SmsProviderEnum.SMSto;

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
            throw new InvalidOperationException("SMSto Api is required.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("SMSto ApiKey is required.");
        }

        if (string.IsNullOrWhiteSpace(options.From))
        {
            throw new InvalidOperationException("SMSto From (sender_id) is required.");
        }

        var url =
            options.Api
            + "?api_key=" + Uri.EscapeDataString(options.ApiKey)
            + "&message=" + Uri.EscapeDataString(body)
            + "&to=" + Uri.EscapeDataString(destination)
            + "&sender_id=" + Uri.EscapeDataString(options.From);

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"SMSto SMS send failed with status {(int)response.StatusCode} ({response.StatusCode}). Response: {Truncate(responseBody)}");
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
    /// Initializes a new instance of the <see cref="SMStoSmsProvider" /> class.
    /// </summary>
    /// <param name="httpClient">HTTP client used to call SMS.to API.</param>
    public SMStoSmsProvider(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }
}

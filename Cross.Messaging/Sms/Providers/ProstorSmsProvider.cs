namespace Cross.Messaging.Sms.Providers;

/// <summary>
/// Prostor SMS HTTP API provider.
/// </summary>
public sealed class ProstorSmsProvider : ISmsProvider
{
    /// <inheritdoc />
    public SmsProviderEnum GetProviderKind() => SmsProviderEnum.ProstorSms;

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
            throw new InvalidOperationException("ProstorSms Api is required.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("ProstorSms ApiKey is required.");
        }

        if (string.IsNullOrWhiteSpace(options.From))
        {
            throw new InvalidOperationException("ProstorSms From (sender) is required.");
        }

        var url =
            options.Api
            + "?phone=" + Uri.EscapeDataString(destination)
            + "&text=" + Uri.EscapeDataString(body)
            + "&sender=" + Uri.EscapeDataString(options.From);

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        var encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(options.ApiKey + ":"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encoded);

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"ProstorSms SMS send failed with status {(int)response.StatusCode} ({response.StatusCode}). Response: {Truncate(responseBody)}");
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
    /// Initializes a new instance of the <see cref="ProstorSmsProvider" /> class.
    /// </summary>
    /// <param name="httpClient">HTTP client used to call Prostor SMS API.</param>
    public ProstorSmsProvider(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }
}

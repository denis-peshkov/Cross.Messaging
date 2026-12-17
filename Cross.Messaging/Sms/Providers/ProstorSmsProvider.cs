namespace Cross.Messaging.Sms.Providers;

/// <summary>
/// Prostor SMS HTTP API provider.
/// </summary>
/// <remarks>
/// <see cref="MessagingSmsProviderOptions.ApiKey"/> must be the Basic credential pair
/// <c>login:password</c> (both sides non-empty). The value is Base64-encoded as-is for the
/// <c>Authorization</c> header.
/// </remarks>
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

        var basicCredential = RequireLoginPasswordApiKey(options.ApiKey);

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
        var encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(basicCredential));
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

    /// <summary>
    /// Ensures <paramref name="apiKey"/> is a non-empty <c>login:password</c> pair for Basic auth.
    /// </summary>
    /// <param name="apiKey">Configured Prostor credential.</param>
    /// <returns>The trimmed <c>login:password</c> string used for Base64 encoding.</returns>
    private static string RequireLoginPasswordApiKey(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "ProstorSms ApiKey is required as login:password (both sides non-empty).");
        }

        var separatorIndex = apiKey.IndexOf(':');
        if (separatorIndex <= 0 || separatorIndex >= apiKey.Length - 1)
        {
            throw new InvalidOperationException(
                "ProstorSms ApiKey must be login:password with both login and password non-empty.");
        }

        var login = apiKey.Substring(0, separatorIndex);
        var password = apiKey.Substring(separatorIndex + 1);
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "ProstorSms ApiKey must be login:password with both login and password non-empty.");
        }

        return apiKey;
    }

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

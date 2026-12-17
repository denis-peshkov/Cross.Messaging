namespace Cross.Messaging.Sms.Providers;

/// <summary>
/// Messaggio HTTP API SMS provider.
/// </summary>
public sealed class MessaggioSmsProvider : ISmsProvider
{
    /// <inheritdoc />
    public SmsProviderEnum GetProviderKind() => SmsProviderEnum.Messaggio;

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
            throw new InvalidOperationException("Messaggio Api is required.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("Messaggio ApiKey is required.");
        }

        if (string.IsNullOrWhiteSpace(options.From))
        {
            throw new InvalidOperationException("Messaggio From is required.");
        }

        var payload = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["recipients"] = new[]
            {
                new Dictionary<string, string>(StringComparer.Ordinal) { ["phone"] = destination },
            },
            ["channels"] = new[] { "sms" },
            ["sms"] = new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["from"] = options.From,
                ["content"] = new[]
                {
                    new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                        ["type"] = "text",
                        ["text"] = body,
                    },
                },
            },
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, options.Api)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Messaggio SMS send failed with status {(int)response.StatusCode} ({response.StatusCode}). Response: {Truncate(responseBody)}");
        }

        MessaggioSendResponse? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<MessaggioSendResponse>(responseBody, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Messaggio SMS send succeeded but response JSON is invalid.", ex);
        }

        var entry = parsed?.Messages?.FirstOrDefault();
        if (entry is null)
        {
            throw new InvalidOperationException("Messaggio SMS send succeeded but messages array is missing.");
        }

        if (entry.Error is not null)
        {
            throw new InvalidOperationException($"Messaggio SMS send failed: {Truncate(FormatError(entry.Error))}");
        }

        if (string.IsNullOrWhiteSpace(entry.MessageId))
        {
            throw new InvalidOperationException("Messaggio SMS send succeeded but message id is missing.");
        }

        return entry.MessageId!;
    }

    private const int MaxErrorResponseLength = 512;

    private static string FormatError(MessaggioMessageError error)
    {
        var title = error.Title?.Trim() ?? string.Empty;
        var detail = error.Detail?.Trim() ?? string.Empty;
        if (title.Length == 0)
        {
            return detail.Length == 0 ? "unknown error" : detail;
        }

        return detail.Length == 0 ? title : $"{title}: {detail}";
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

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="MessaggioSmsProvider" /> class.
    /// </summary>
    /// <param name="httpClient">HTTP client used to call Messaggio API.</param>
    public MessaggioSmsProvider(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    private sealed class MessaggioSendResponse
    {
        [JsonPropertyName("messages")]
        public List<MessaggioMessageResult>? Messages { get; set; }
    }

    private sealed class MessaggioMessageResult
    {
        [JsonPropertyName("message_id")]
        public string? MessageId { get; set; }

        [JsonPropertyName("error")]
        public MessaggioMessageError? Error { get; set; }
    }

    private sealed class MessaggioMessageError
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("detail")]
        public string? Detail { get; set; }
    }
}

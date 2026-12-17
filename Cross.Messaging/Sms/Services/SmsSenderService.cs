namespace Cross.Messaging.Sms.Services;

/// <inheritdoc />
public class SmsSenderService : ISmsSenderService
{
    private readonly ILogger<SmsSenderService> _logger;
    private readonly MessagingSmsOptions _options;
    private readonly IReadOnlyDictionary<SmsProviderEnum, ISmsProvider> _providers;

    /// <summary>
    /// Initializes a new instance of the <see cref="SmsSenderService" /> class.
    /// </summary>
    /// <param name="logger">Logger for send operation events and errors.</param>
    /// <param name="options">Snapshot with SMS sender configuration.</param>
    /// <param name="providers">Registered SMS providers.</param>
    public SmsSenderService(
        ILogger<SmsSenderService> logger,
        IOptionsSnapshot<MessagingSmsOptions> options,
        IEnumerable<ISmsProvider> providers)
    {
        _logger = logger;
        _options = options.Value;
        _providers = providers.ToDictionary(p => p.GetProviderKind(), p => p);
    }

    /// <inheritdoc />
    public async Task<string> SendAsync(string destination, string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw new ArgumentException("Destination phone number is required.", nameof(destination));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Body is required.", nameof(body));
        }

        var providerType = ResolveProviderKind(destination);
        if (providerType is null)
        {
            throw new InvalidOperationException(
                "SMS provider is not configured. Set MessagingSms:DefaultProvider or CountryProviders.");
        }

        if (!_providers.TryGetValue(providerType.Value, out var provider))
        {
            throw new InvalidOperationException($"SMS provider '{providerType.Value}' is not registered.");
        }

        if (!TryGetProviderOptions(providerType.Value, out var providerOptions))
        {
            throw new InvalidOperationException(
                $"SMS provider settings for '{providerType.Value}' are missing under MessagingSms:Providers.");
        }

        var maskedDestination = PhoneDestinationMask.Mask(destination);
        _logger.LogInformation(
            "Sending SMS via {Provider} to {Destination}.",
            providerType.Value,
            maskedDestination);

        try
        {
            var messageId = await provider.SendAsync(destination, body, providerOptions, cancellationToken)
                .ConfigureAwait(false);

            _logger.LogInformation(
                "SMS sent via {Provider}. MessageId={MessageId}.",
                providerType.Value,
                messageId);

            return messageId;
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not ArgumentException)
        {
            _logger.LogError(ex, "Failed to send SMS via {Provider} to {Destination}.", providerType.Value, maskedDestination);
            if (ex is InvalidOperationException)
            {
                throw;
            }

            throw new InvalidOperationException($"Failed to send SMS via '{providerType.Value}'.", ex);
        }
    }

    private SmsProviderEnum? ResolveProviderKind(string destination)
    {
        if (PhoneCountryResolver.TryResolve(destination, out var country) &&
            TryGetCountryProvider(country, out var mapped))
        {
            return mapped;
        }

        return _options.DefaultProvider;
    }

    private bool TryGetCountryProvider(string country, out SmsProviderEnum providerType)
    {
        providerType = default;
        if (_options.CountryProviders is null)
        {
            return false;
        }

        foreach (var pair in _options.CountryProviders)
        {
            if (string.Equals(pair.Key, country, StringComparison.OrdinalIgnoreCase))
            {
                providerType = pair.Value;
                return true;
            }
        }

        return false;
    }

    private bool TryGetProviderOptions(SmsProviderEnum providerType, out MessagingSmsProviderOptions providerOptions)
    {
        providerOptions = null!;
        if (_options.Providers is null)
        {
            return false;
        }

        return _options.Providers.TryGetValue(providerType, out providerOptions) && providerOptions is not null;
    }
}

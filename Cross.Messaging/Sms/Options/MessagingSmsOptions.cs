namespace Cross.Messaging.Sms.Options;

/// <summary>
/// Configuration options for SMS sender services.
/// </summary>
public class MessagingSmsOptions
{
    /// <summary>
    /// Configuration section name for binding SMS settings.
    /// </summary>
    public const string SectionName = "MessagingSms";

    /// <summary>
    /// Provider used when the destination country is missing from <see cref="CountryProviders" />.
    /// </summary>
    public SmsProviderEnum? DefaultProvider { get; set; }

    /// <summary>
    /// Maps ISO country codes (for example <c>US</c>, <c>UA</c>) to SMS provider types.
    /// </summary>
    public Dictionary<string, SmsProviderEnum> CountryProviders { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Provider-specific settings keyed by provider type.
    /// </summary>
    public Dictionary<SmsProviderEnum, MessagingSmsProviderOptions> Providers { get; set; } = new();
}

/// <summary>
/// Settings for a single SMS provider instance.
/// </summary>
public class MessagingSmsProviderOptions
{
    /// <summary>
    /// API key / bearer token / login credential used to authenticate with the provider.
    /// </summary>
    /// <remarks>
    /// For <c>ProstorSms</c>, this must be the Basic pair <c>login:password</c> (both sides non-empty).
    /// </remarks>
    public string ApiKey { get; set; }

    /// <summary>
    /// Sender address in E.164 format, short code, or alphanumeric sender ID.
    /// </summary>
    public string From { get; set; }

    /// <summary>
    /// Optional messaging profile identifier (required by some Telnyx send modes).
    /// </summary>
    public string MessagingProfileId { get; set; }

    /// <summary>
    /// Provider HTTP endpoint URL (required by ProstorSms, SMSto, Messaggio, IntisTele).
    /// </summary>
    public string Api { get; set; }
}

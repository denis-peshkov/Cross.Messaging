namespace Cross.Messaging.Sms.Legacy.Options;

// ReSharper disable once InconsistentNaming
public class LegacySmsOptions
{
    public string FromUserName { get; set; }

    public string TemplateDefault { get; set; }

    public string ProviderDefault { get; set; }

    public string ProviderNames { get; set; }

    public ProviderOptions[] Providers { get; set; }
}

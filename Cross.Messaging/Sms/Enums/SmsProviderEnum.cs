namespace Cross.Messaging.Sms.Enums;

/// <summary>
/// Supported SMS provider backends.
/// </summary>
[SuppressMessage("ReSharper", "InconsistentNaming")]
public enum SmsProviderEnum
{
    Telnyx,
    SMSClub,
    ProstorSms,
    SMSto,
    Messaggio,
    IntisTele,
}

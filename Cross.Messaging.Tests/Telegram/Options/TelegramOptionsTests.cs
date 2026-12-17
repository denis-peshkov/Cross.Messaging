namespace Cross.Messaging.Tests.Telegram.Options;

[Category("Unit")]
public sealed class TelegramOptionsTests
{
    [Test]
    public void SectionName_ShouldMatchMessagingTelegramKey()
    {
        TelegramOptions.SectionName.Should().Be("MessagingTelegram");
    }
}

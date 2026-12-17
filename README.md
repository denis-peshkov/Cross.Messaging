[![License](https://img.shields.io/github/license/denis-peshkov/Cross.Messaging)](LICENSE.md)
[![GitHub Release Date](https://img.shields.io/github/release-date/denis-peshkov/Cross.Messaging?label=released)](https://github.com/denis-peshkov/Cross.Messaging/releases)
[![NuGetVersion](https://img.shields.io/nuget/v/Cross.Messaging.svg)](https://nuget.org/packages/Cross.Messaging/)
[![NugetDownloads](https://img.shields.io/nuget/dt/Cross.Messaging.svg)](https://nuget.org/packages/Cross.Messaging/)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=Cross.Messaging&metric=coverage)](https://sonarcloud.io/summary/new_code?id=Cross.Messaging)
[![issues](https://img.shields.io/github/issues/denis-peshkov/Cross.Messaging)](https://github.com/denis-peshkov/Cross.Messaging/issues)
[![.NET PR](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/dotnet.yml/badge.svg?event=pull_request)](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/dotnet.yml)

![Size](https://img.shields.io/github/repo-size/denis-peshkov/Cross.Messaging)
[![GitHub contributors](https://img.shields.io/github/contributors/denis-peshkov/Cross.Messaging)](https://github.com/denis-peshkov/Cross.Messaging/contributors)
[![GitHub commits since latest release (by date)](https://img.shields.io/github/commits-since/denis-peshkov/Cross.Messaging/latest?label=new+commits)](https://github.com/denis-peshkov/Cross.Messaging/commits/master)
![Activity](https://img.shields.io/github/commit-activity/w/denis-peshkov/Cross.Messaging)
![Activity](https://img.shields.io/github/commit-activity/m/denis-peshkov/Cross.Messaging)
![Activity](https://img.shields.io/github/commit-activity/y/denis-peshkov/Cross.Messaging)

![TFM](https://img.shields.io/badge/TFM-netstandard2.1%20%7C%20net6.0%20%7C%20net7.0%20%7C%20net8.0%20%7C%20net9.0%20%7C%20net10.0%20%7C%20net11.0-512BD4)

# Cross.Messaging

A set of libraries for sending messages across multiple channels.

Current focus:
- Email (`Cross.Messaging.Email.*`)
- SMS (`Cross.Messaging.Sms.*`)
- Telegram (`Cross.Messaging.Telegram.*`)
- Viber (`Cross.Messaging.Viber.*`)
- WatsApp (`Cross.Messaging.WatsApp.*`)

**Supported targets:** .NET Standard 2.1, .NET 6, .NET 7, .NET 8, .NET 9, .NET 10, .NET 11

## Install NuGet package

Install the _Cross.Messaging_ [NuGet package](https://www.nuget.org/packages/Cross.Messaging/) into your .NET project:

```powershell
Install-Package Cross.Messaging
```

or

```bash
dotnet add package Cross.Messaging
```

## Quick start

### Register the email sender in DI

```csharp
services.AddEmailSender(configuration);
```

`AddEmailSender`:
- binds the `MessagingEmail` configuration section to `MessagingEmailOptions`
- registers `IEmailSenderService` -> `EmailSenderService` (scoped)

### Email sender API

`IEmailSenderService` currently exposes:

- `SendAsync(toName, toEmail, subject, body, cancellationToken)`
- `SendAsync(toName, toEmail, subject, body, priority, cancellationToken)`
- `SendAsync(toName, toEmail, subject, textBody, htmlBody, cancellationToken)`
- `SendAsync(toName, toEmail, subject, textBody, htmlBody, priority, cancellationToken)`
- `SendAsync(toName, toEmail, subject, textBody, htmlBody, attachments, cancellationToken)`
- `SendAsync(toName, toEmail, subject, textBody, htmlBody, priority, attachments, cancellationToken)`
- `SendAsyncWithContentIds(toName, toEmail, subject, textBody, htmlBody, attachments, contentIdMap, cancellationToken)`
- `SendAsyncWithContentIds(toName, toEmail, subject, textBody, htmlBody, priority, attachments, contentIdMap, cancellationToken)`

If you use attachment overloads, pass `IReadOnlyCollection<IFormFile>?` (`Microsoft.AspNetCore.Http`).

Example:

```csharp
await emailSender.SendAsync(
    toName: "User",
    toEmail: "user@example.com",
    subject: "Hello",
    textBody: "Plain text body",
    htmlBody: "<p>HTML body</p>",
    priority: XMessagePriority.Normal,
    attachments: null,
    cancellationToken: cancellationToken);
```

### Sample email configuration

```json
{
  "MessagingEmail": {
    "SmtpHost": "smtp.example.com",
    "SmtpPort": 587,
    "UseSsl": true,
    "SecureSocket": "StartTls",
    "CheckCertificateRevocation": true,
    "SmtpLogin": "login",
    "SmtpPassword": "password",
    "FromUserName": "App Messaging",
    "FromUserAddress": "no-reply@example.com",
    "RecipientOverride": "",
    "BccRecipients": [
      {
        "Name": "Audit Bot",
        "Email": "audit@example.com"
      }
    ]
  }
}
```

`CheckCertificateRevocation` applies to MailKit send flows (text+HTML / attachments). Default is `true`. Set to `false` only when CRL/OCSP checks fail in constrained networks (for example local/VPN).

`BccRecipients` is optional; when configured, each entry is added to outgoing messages as BCC.

Entries with empty `Email` are ignored.

### Register the SMS sender in DI

```csharp
services.AddSmsSender(configuration);
```

`AddSmsSender`:
- binds the `MessagingSms` configuration section to `MessagingSmsOptions`
- registers `ISmsSenderService` -> `SmsSenderService` (scoped)
- registers an SMS provider only when it is referenced by `DefaultProvider` or `CountryProviders` and also has settings under `MessagingSms:Providers` (evaluated at startup; restart if a reload references a provider that was not registered then)

`ISmsSenderService.SendAsync(destination, body, cancellationToken)` expects `destination` in E.164 (`+...`). The country is resolved from the calling code (longest-prefix match); NANP `+1` maps to `US`.

`DefaultProvider` is used for all destinations unless the resolved country has an override in `CountryProviders` (list only exceptions there, not every country).

### Sample SMS configuration

```json
{
  "MessagingSms": {
    "DefaultProvider": "Telnyx",
    "CountryProviders": {
      "RO": "SmsClub"
    },
    "Providers": {
      "Telnyx": {
        "ApiKey": "KEY",
        "From": "+15551234567",
        "MessagingProfileId": ""
      },
      "SMSClub": {
        "ApiKey": "TOKEN",
        "From": "MySender"
      },
      "ProstorSms": {
        "Api": "https://api.prostor.example/send",
        "ApiKey": "login:password",
        "From": "SENDER"
      }
    }
  }
}
```

Provider keys and values use `SmsProviderEnum` names (`Telnyx`, `SMSClub`, `ProstorSms`, `SMSto`, `Messaggio`, `IntisTele`, …).

`MessagingProfileId` is optional and used for Telnyx modes that require a messaging profile (for example number pool / alphanumeric sender).

For SMSClub, `ApiKey` is the Bearer token and `From` is the alphanumeric sender name (`src_addr`).

For ProstorSms / SMSto / Messaggio / IntisTele, `Api` is the provider HTTP endpoint URL and `From` is the sender id. For ProstorSms, `ApiKey` must be the Basic pair `login:password` (both sides non-empty). For SMSto / Messaggio / IntisTele, `ApiKey` is the provider token / credential.

### SMS segment length (SMSClub)

Segment counts are the same across operators. Cyrillic / emoji / other UCS-2 characters shrink capacity sharply versus Latin (GSM-7).

| Parts | Latin characters | Cyrillic characters |
| --- | --- | --- |
| 1 | 160 | 70 |
| 2 | 306 | 134 |
| 3 | 459 | 201 |
| 4 | 612 | 268 |

Maximum supported length is **4 parts** (612 Latin / 268 Cyrillic). Prefer **≤ 3 parts**. For OTP, keep the body to **1 segment** (Latin ≤ 160, Cyrillic ≤ 70).

### Register the Telegram sender in DI

```csharp
services.AddTelegramSender(configuration);
```

`AddTelegramSender`:
- binds the `MessagingTelegram` configuration section to `TelegramOptions`
- registers `ITelegramSenderService` -> `TelegramSenderService` (scoped)

`Api` + `Token` are read from configuration (no need to pass options into each send call). Pass `channelId` (chat id or `@channel`); the bot must be an admin of that chat/channel. For photos, pass a **public image URL** (`sendPhoto`).

Example:

```csharp
// ITelegramSenderService telegramSender + IOptions<TelegramOptions> telegramOptions
var channelId = telegramOptions.Value.Channels.StandardId;

await telegramSender.SendMessage(
    msg: "Hello from Cross.Messaging",
    channelId: channelId);

await telegramSender.SendPicture(
    picture: "https://example.com/image.png",
    channelId: "-1001234567890");
```

### Sample Telegram configuration

```json
{
  "MessagingTelegram": {
    "Api": "https://api.telegram.org/bot",
    "Token": "123456:ABC-DEF",
    "Channels": {
      "StandardId": "@my_channel",
      "CorporateId": "-1001234567890"
    }
  }
}
```

`Channels` is optional helper storage for the host; send methods still take `channelId` explicitly.

## Unit tests

Tests use the **Given_When_Then** naming style:

- **Given** — context and preconditions.
- **When** — the action under test.
- **Then** — the expected outcome.

Example: `Given_ValidSmtpOptions_When_SendAsync_Then_UsesConfiguredHost`.

Tests live in `Cross.Messaging.Tests/` (for example `Email/`, `Sms/`).

Available NUnit categories:
- `Unit`
- `Integration`

Run only unit tests (NUnit `Category=Unit`):

```bash
dotnet test Cross.Messaging.Tests/Cross.Messaging.Tests.csproj --filter "Category=Unit"
```

Run only integration tests (NUnit `Category=Integration`):

```bash
dotnet test Cross.Messaging.Tests/Cross.Messaging.Tests.csproj --filter "Category=Integration"
```

## Code coverage

Run tests with code coverage (`opencover`):

```bash
dotnet test Cross.Messaging.Tests/Cross.Messaging.Tests.csproj \
 --collect:"XPlat Code Coverage" \
 --results-directory ./TestResults \
 -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
```

## Release notes

See [docs/CHANGELOG.md](docs/CHANGELOG.md). Breaking changes: [docs/BREAKING.md](docs/BREAKING.md).

## Contributing

Contribution is welcomed. See [CONTRIBUTING.md](docs/CONTRIBUTING.md). If you open a PR, please include tests for the changed behavior.

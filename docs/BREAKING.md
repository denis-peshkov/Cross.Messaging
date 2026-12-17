# Breaking changes (NuGet consumers)

Breaking changes for **Cross.Messaging**, grouped by **from → to** package version.
Sections are **newest first** (top) → **oldest last** (bottom). When skipping releases, apply every intervening section **from oldest to newest** (bottom-up through the relevant range).

| Upgrade path | Section |
|---|---|
| `2.4.1` → `2.4.2+` | [From 2.4.1 to 2.4.2](#from-241-to-242) |

Breaking-change details live **only** in this file. [`Cross.Messaging/config.nuspec`](../Cross.Messaging/config.nuspec) `releaseNotes` should link here and must not duplicate the versioned sections.

---

## From 2.4.1 to 2.4.2

Release: [v2.4.2](https://github.com/denis-peshkov/Cross.Messaging/releases/tag/v2.4.2).

### SMS provider contract

| Change | Action |
|---|---|
| `ISmsProvider.Name` (`string`) removed | Implement `SmsProviderEnum GetProviderKind()` instead |
| `SmsClubSmsProvider` renamed | Use `SMSClubSmsProvider` (type and DI registration) |
| `MessagingSmsOptions.DefaultProvider` | Was `string`; now `SmsProviderEnum?` |
| `MessagingSmsOptions.CountryProviders` | Values were `string`; now `SmsProviderEnum` |
| `MessagingSmsOptions.Providers` | Keys were `string`; now `SmsProviderEnum` (JSON/config keys remain provider enum names, e.g. `Telnyx`, `SMSClub`) |
| New providers | ProstorSms, SMSto, Messaggio, IntisTele require `Providers:{Name}:Api` (HTTP endpoint) plus credentials |
| Enum names | Prefer config keys `SMSto` / `IntisTele` (case-insensitive; legacy spellings still parse) |
| ProstorSms `ApiKey` | Must be `login:password` (both sides non-empty); Basic encodes that pair as-is (legacy sent `Login:` with empty password) |

Appsettings still use string keys/values that parse to `SmsProviderEnum` (case-insensitive). Custom `ISmsProvider` implementations must return `GetProviderKind()`.

### Masking namespaces

| Change | Action |
|---|---|
| `Cross.Messaging.Masking.*` | Move usings to `Cross.Messaging.Common.Masking` (`EmailRecipientMask`, `PhoneDestinationMask`) |

### Telegram enums

| Change | Action |
|---|---|
| `Cross.Messaging.Telegram.Enum.TelegramChannelTypeEnum` | Use `Cross.Messaging.Telegram.Enums.TelegramChannelTypeEnum` |

### License

| Change | Action |
|---|---|
| MIT → Apache 2.0 | Review `LICENSE.md` / NOTICE obligations for redistribution |


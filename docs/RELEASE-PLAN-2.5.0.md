Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `2.5.0` · **ветка:** `dev` (`aa1c119`) · **база:** `origin/master` (`v2.4.1` / `b14ffac`) · **дата:** `2026-12-17`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.Messaging/releases/tag/v2.5.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** —
>
> Дельта: `origin/master...HEAD` — **17** коммита · **84** файлов · **+3900 / −333**. Open C/H/M/L пустые.

**CodeRabbit:**
- `2026-12-17` · log `.cursor/skills/coderabbit/.cache/cr-dev-vs-origin-master-all-20261217-181802.jsonl` · 5 findings (0 Critical, 5 Major, 0 Minor) → Open C/H/M/L пустые.

**PR:** —

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

---

## Средний (противоречия / баги контрактов)

---

## Низкий (техдолг / несогласованности)

---

## Принято (осознанный trade-off)

- Discord embed/message DTOs shipped without a Discord sender (scaffold for a later channel).
- SMS `Providers` dictionary typed as `Dictionary<SmsProviderEnum, …>`; host JSON/config keys remain enum names (case-insensitive parse).
- License switch MIT → Apache 2.0 is intentional for this release (see BREAKING).
- ProstorSms `ApiKey` = Basic `login:password` (both non-empty); no separate Password option.
- Oversized Telegram text: create template via `sendMessage`, then `editMessageText` per ≤4096 chunk (create vs edit differ for HTML/length).
- SemVer target **2.5.0** (`GitVersion.yml` `next-version: 2.5.0` floor) — Minor over `v2.4.1` for TFM `net11.0` + consumer-breaking SMS/Telegram/masking/license surface.

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ #L8 .github + CONTRIBUTING for Messaging | Issue/PR templates, workflows, `docs/CONTRIBUTING.md`, CodeRabbit path_instructions |
| ✅ #L7 net11.0 TFM | Library + tests + nuspec + CI `11.0.x`; Extensions `11.0.1` |
| ✅ #M6 CHANGELOG/BREAKING → 2.5.0 | `## v2.5.0` + BREAKING From 2.4.1→2.5.0 |
| ✅ #L2 origin remote → Cross.Messaging | `git remote set-url origin git@github.com:denis-peshkov/Cross.Messaging.git` |
| ✅ #L1 GitVersion next-version floor | Floor lifted to `2.5.0` (was cosmetic `2.0.0`) |
| ✅ #M1 nuspec releaseNotes | Short 2.5.0 summary + CHANGELOG / BREAKING links |
| ✅ #H2 SMS/Telegram provider tests tracked | Provider + Telegram Extensions/Options/Services tests in git |
| ✅ #H1 nuspec LICENSE.md pack path | `<file src="../LICENSE.md" target="LICENSE.md" />` matches metadata |
| ✅ #H7 Telegram split 4096 + template then edit | Decoded chunks; sendMessage stub → editMessageText for oversized |
| ✅ #H6 Telegram PublishToTelegramChannel return codes | 0 both · 1 only image · 2 nothing; picture then message |
| ✅ #H5 Messaggio parse message_id / recipient error | HTTP 2xx JSON: return message_id; throw on error entry |
| ✅ #H4 ProstorSms ApiKey login:password | Documented + validate both sides; Basic encodes pair as-is |
| ✅ #H3 BREAKING From 2.4.1→2.5.0 | SMS contract, masking NS, Telegram enum NS, Apache, Prostor ApiKey |
| ✅ #M2 CHANGELOG v2.5.0 | English section for library / license / tests / docs / tooling |
| ✅ #M3 Telegram AddTelegramSender DI | Options + scoped `ITelegramSenderService` |
| ✅ #M4 Unified SMS providers | Prostor / SMSto / Messaggio / IntisTele on `ISmsProvider`; `GetProviderKind` + enum options |
| ✅ #M5 Masking → Common.Masking | Namespace move for email/phone masks |
| ✅ #L4 Discord embed DTOs | Author/Embed/Field/Footer/Image/Thumbnail stubs |
| ✅ #L5 Apache 2.0 LICENSE.md | Replaced MIT `LICENSE` |
| ✅ #L6 Email ConfigureAwait(false) | Async sender paths |

---

## Что в библиотеке уже нормально

- `AddSmsSender` registers a provider only when referenced by `DefaultProvider` / `CountryProviders` **and** present under `Providers`.
- Telnyx / SMSClub send flows remain; new providers share `ISmsSenderService` routing.
- Short Telegram messages (≤4096) use a single `sendMessage`; oversized use template→edit per chunk.
- Email public method signatures unchanged (formatting + `ConfigureAwait` only).
- Masking helpers available under `Cross.Messaging.Common.Masking`.
- TFMs: `netstandard2.1` + `net6.0`–`net11.0`.
- Local Unit suite: **175** passed × net6–11 (`Category=Unit`) on tip.
- Readiness checklist: [`RELEASE-PLAN-to-master.md`](RELEASE-PLAN-to-master.md).

---

## Приоритет фиксов

_(пусто — open C/H/M/L пустые; ship gate → [`RELEASE-PLAN-to-master.md`](RELEASE-PLAN-to-master.md); backlog → [`TO-DO.md`](TO-DO.md).)_

Кросс-версионный backlog: [`TO-DO.md`](TO-DO.md) (L3: missing CHANGELOG `v2.4.1`).

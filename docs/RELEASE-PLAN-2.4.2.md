Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `2.4.2` · **ветка:** `dev` · **база:** `origin/master` (`v2.4.1`) · **дата:** `2026-12-17`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.Messaging/releases/tag/v2.4.2
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** —
>
> Дельта: `origin/master...HEAD` — **4** коммита · **61** файлов · **+1784 / −308**. Open: C0 H2 M1 L2.

**CodeRabbit:**
- не запускался.

**PR:** —

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

### H1. nuspec packs missing `LICENSE`

⬜ `config.nuspec` `<file src="../LICENSE" target="LICENSE" />` — файла `LICENSE` нет (остался `LICENSE.md`). Pack/NuGet license asset сломается. Исправить путь/`target` под Apache file.

### H2. Untracked SMS/Telegram provider tests

⬜ В WT не закоммичены `Intistele` / `Messaggio` / `Prostor` / `SmsTo` provider tests и Telegram `Extensions`/`Options` tests — покрытие дельты неполное до commit.

---

## Средний (противоречия / баги контрактов)

### M1. nuspec `releaseNotes` still inline historical dump

⬜ `releaseNotes` в `config.nuspec` — старые bullets (Bcc / priority), не ссылки на [`CHANGELOG.md`](CHANGELOG.md) / [`BREAKING.md`](BREAKING.md) для 2.4.2.

---

## Низкий (техдолг / несогласованности)

### L1. GitVersion `next-version: 2.0.0` stale

⬜ Floor в `GitVersion.yml` ниже уже опубликованных `v2.4.x`; на поведение с тегами почти не влияет, но путает читателей — поднять или задокументировать.

### L2. Local `origin` still `Cross.Notification.git`

⬜ `git remote get-url origin` → Notification; GitHub канон — Cross.Messaging. Чинить `set-url` (не блокер CI).

---

## Принято (осознанный trade-off)

- Discord embed/message DTOs shipped without a Discord sender (scaffold for a later channel).
- SMS `Providers` dictionary typed as `Dictionary<SmsProviderEnum, …>`; host JSON/config keys remain enum names (case-insensitive parse).
- License switch MIT → Apache 2.0 is intentional for this release (see BREAKING).
- Target SemVer kept at **2.4.2** (develop Patch from `v2.4.1`); owner may cut `release/*` Minor **2.5.0** if preferred for the breaking surface.

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ #H3 BREAKING From 2.4.1→2.4.2 | Documented SMS contract, masking NS, Telegram enum NS, Apache license |
| ✅ #M2 CHANGELOG v2.4.2 | English section for library / license / tests / docs / tooling |
| ✅ #M3 Telegram AddTelegramSender DI | Options + scoped `ITelegramSenderService` |
| ✅ #M4 Unified SMS providers | Prostor/SmsTo/Messaggio/Intistele on `ISmsProvider`; `GetProviderKind` + `SmsProviderEnum` options |
| ✅ #M5 Masking → Common.Masking | Namespace move for email/phone masks |
| ✅ #L4 Discord embed DTOs | Author/Embed/Field/Footer/Image/Thumbnail stubs |
| ✅ #L5 Apache 2.0 LICENSE.md | Replaced MIT `LICENSE` |
| ✅ #L6 Email ConfigureAwait(false) | Async sender paths |

---

## Что в библиотеке уже нормально

- `AddSmsSender` still registers a provider only when referenced by `DefaultProvider` / `CountryProviders` **and** present under `Providers`.
- Telnyx / SMSClub send flows remain; new providers share the same `ISmsSenderService` routing.
- Email public method signatures unchanged (formatting + `ConfigureAwait` only).
- Masking helpers still available under the new namespace.

---

## Приоритет фиксов

1. **H1** — починить pack path `LICENSE` → `LICENSE.md` в nuspec (и `target`, если нужен).
2. **H2** — закоммитить untracked provider/Telegram tests.
3. **M1** — `releaseNotes` → ссылки на CHANGELOG / BREAKING.
4. **L1–L2** — по желанию до/после PR.

Кросс-версионный backlog: [`TO-DO.md`](TO-DO.md) (L3: missing CHANGELOG `v2.4.1`).

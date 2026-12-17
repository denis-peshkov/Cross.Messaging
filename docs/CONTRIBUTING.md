# Contributing to Cross.Messaging

Thank you for your interest in the project.

## Quick links

- [Report an issue](https://github.com/denis-peshkov/Cross.Messaging/issues/new/choose)
- [Open PRs](https://github.com/denis-peshkov/Cross.Messaging/pulls)
- [CI (.NET)](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/dotnet.yml)
- [CI (back-merge master → dev)](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/backmerge-master-to-dev.yml)
- [Branch policy](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/branch-policy.yml)
- [Breaking gate](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/breaking-gate.yml)
- [Triage](https://github.com/denis-peshkov/Cross.Messaging/actions/workflows/triage.yml)
- [SonarCloud](https://sonarcloud.io/summary/new_code?id=Cross.Messaging)
- [NuGet](https://www.nuget.org/packages/Cross.Messaging/)
- [README](../README.md)
- [Release notes](CHANGELOG.md)
- Breaking changes: [`docs/BREAKING.md`](BREAKING.md)
- Release readiness: [`docs/RELEASE-PLAN-to-master.md`](RELEASE-PLAN-to-master.md)
- Open backlog: [`docs/TO-DO.md`](TO-DO.md)

---

## What is Cross.Messaging?

**Cross.Messaging** is a NuGet library for sending messages across channels:

- Email (`AddEmailSender`, `IEmailSenderService`, `MessagingEmail`);
- SMS (`AddSmsSender`, `ISmsSenderService`, `MessagingSms`, providers such as Telnyx / SMSClub / ProstorSms / SMSto / Messaggio / IntisTele);
- Telegram (`AddTelegramSender`, `ITelegramSenderService`, `MessagingTelegram`);
- Shared helpers (e.g. `Cross.Messaging.Common.Masking`) and Discord embed DTO stubs.

Supported TFMs: **netstandard2.1**, **net6.0**–**net11.0**.

---

## How you can help

| Type | Examples |
|---|---|
| **Report** | Bug with repro steps, package version, TFM, channel/provider |
| **Fix** | Provider send bug, DI registration, masking, Telegram chunking |
| **Build** | New provider option, tests, README samples |
| **Review** | PR review, especially credentials handling and public API |
| **Document** | README, `docs/CHANGELOG.md`, `docs/BREAKING.md`, release plans |

---

## Development principles

### Secrets and credentials first

Do not log or commit SMTP passwords, provider API keys, Telegram bot tokens, or production secrets. Prefer placeholders in samples and issues.

### Public surface is a contract

`AddEmailSender` / `AddSmsSender` / `AddTelegramSender`, public send APIs, and options shapes are contracts for NuGet consumers. Breaking changes require an entry in `docs/BREAKING.md` (`config.nuspec` `releaseNotes` carries a short summary + links, not a full duplicate).

### Minimal diff

Do not mix refactoring, formatting untouched files, and a feature in one PR.

### Repository conventions

- `.editorconfig` — style source (UTF-8 BOM for `.cs` / `.csproj` / `.sln` / `.slnx`, LF, 4 spaces for `.cs`).
- `GlobalUsings.cs` — prefer shared usings; `ImplicitUsings` = `disable`.
- Tests — **NUnit** + FluentAssertions; prefer `Given[X]_When[Y]_Then[Z]`; `[Category]` on each test method.

---

## In scope / out of scope

### In scope

- `Cross.Messaging/` — library;
- `Cross.Messaging.Tests/` — unit / integration tests;
- `README.md`, `docs/CHANGELOG.md`, `docs/BREAKING.md`, `Cross.Messaging/config.nuspec`;
- CI under `.github/workflows/`.

### Out of scope (without maintainer discussion)

- Large aesthetics-only refactors;
- New external dependencies without a strong reason;
- Consumer-breaking changes without `docs/BREAKING.md`;
- Secrets in commits.

---

## Branches and releases

```
                        ┌──── CI merge ─────────┐     (master → dev, no PR)
feature/* ──┐           ▼                       │
fix/*     ──┼── PR ──► dev ── merge ──► master ─┴─► NuGet + git tag
chore/*   ──┘                              ▲
                                           │
                                 release/* / hotfix/* (owner only)
```

| Branch | Purpose | Who |
|---|---|---|
| `master` | Stable release; **stable** git tag (`vX.Y.Z`), NuGet push | **Owner only** |
| `release/*` / `hotfix/*` | Release / urgent patch prep | **Owner only** |
| `dev` | Feature integration; NuGet pre-release; **never** creates git tags | **Default PR target** |
| `feature/*` / `fix/*` / `chore/*` | Contributor work (build/test only) | Contributors |

**Access rules** (`.github/workflows/branch-policy.yml`):

- Contributors open PRs **only into `dev`**.
- PRs / pushes to `master`, `release/*`, `hotfix/*` — repository owner only.
- After `master` updates, CI back-merges `master` → `dev` via `TAGTOKEN` (`.github/workflows/backmerge-master-to-dev.yml`).

Versioning: **GitVersion** (`GitVersion.yml`). `commit-message-incrementing: Disabled`.

---

## Branch naming

Prefix + kebab-case: `feature/…`, `fix/…`, `chore/…`, `release/…`, `hotfix/…`.

---

## Commit messages

Clear English, imperative style. Breaking consumer changes: `BREAKING:` in the PR title.

---

## Pull request process

1. Branch from `dev`: `feature/short-description`.
2. Minimal diff; update `docs/BREAKING.md` when needed.
3. Tests required (see below).
4. Open PR → **`dev`** (contributors). Owner may target `master` / `release/*` / `hotfix/*`.
5. Breaking → PR title `BREAKING:` — gate adds `breaking-changes` and blocks until owner adds `breaking-approved`.

---

## Testing

```bash
dotnet build Cross.Messaging.slnx
dotnet test Cross.Messaging.Tests/Cross.Messaging.Tests.csproj
dotnet test Cross.Messaging.Tests/Cross.Messaging.Tests.csproj --filter "Category=Unit"
```

With OpenCover (CI-style):

```bash
dotnet test Cross.Messaging.Tests/Cross.Messaging.Tests.csproj \
  --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
```

---

## Code of conduct

Be respectful. No harassment. Maintainers may close abusive issues/PRs.

---

## License

Contributions are under the [Apache License 2.0](../LICENSE.md).

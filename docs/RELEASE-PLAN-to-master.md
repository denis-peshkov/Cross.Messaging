# Release readiness plan `dev` → `master`

> **Purpose:** checklist before merging into `master` for a NuGet release.
> **Product:** Cross.Messaging
> **Current target:** `2.4.2` (inferred: latest stable `v2.4.1` + develop Patch; local GitVersion unavailable — CPU AdvSimd/LSE) · branch `dev` · tip `8c086a3`
> **Version plan:** [`docs/RELEASE-PLAN-2.4.2.md`](RELEASE-PLAN-2.4.2.md) · backlog [`TO-DO.md`](TO-DO.md)
> **Comparison base:** `origin/master` (`v2.4.1` / `b14ffac`) · merge-base `b14ffac`
> **Legend:** ⬜ open · ✅ done · 🟨 partial · ❌ blocker
> **Related:** [`BREAKING.md`](BREAKING.md) · [`CHANGELOG.md`](CHANGELOG.md)
> **Updated:** 2026-12-17
> **Sources:** `git` `origin/master...HEAD` — **4** commits · **61** files · **+1784 / −308**
> **Maintenance:** `node .cursor/skills/release-plan/scripts/release-plan-to-master.mjs --write`
> **Note:** local `origin` URL still points at `Cross.Notification.git`; GitHub canonical repo is [denis-peshkov/Cross.Messaging](https://github.com/denis-peshkov/Cross.Messaging).

**Change summary:** **29** items — ✅ **8** (28%) · 🟨 **5** (17%) · ⬜ **14** (48%) · ❌ **2** (7%)

---

## Change summary

| Metric | Value |
|---|---|
| Commits (`origin/master..HEAD`) | **4** |
| Files | **61** · **+1784 / −308** |
| Working tree | Untracked provider/Telegram tests (+ `.cursor/` + release docs WT) |
| Remote branch | `dev` tracking; **no open PR** → `master` / `dev` |
| Tests | Part of delta; additional untracked test files not committed |
| PR | — |
| CodeRabbit | — (не запускался на эту дельту) |
| Version-plan open C/H/M/L | Open: **H2** · **M1** · **L2** (C0) · see [`RELEASE-PLAN-2.4.2.md`](RELEASE-PLAN-2.4.2.md) |

| Area | Files (≈) | Role in release |
|---|---|---|
| SMS | providers + DI + `SmsProviderEnum` | Legacy providers → unified `ISmsProvider`; `Name` → `GetProviderKind()`; `SmsClubSmsProvider` → `SMSClubSmsProvider` |
| Telegram | options / extensions / sender | `AddTelegramSender` DI + scoped sender |
| Common | Masking move | `Cross.Messaging.Masking` → `Cross.Messaging.Common.Masking` |
| Discord | DTO stubs | Embed/message DTOs (no sender yet) |
| License / docs | `LICENSE.md`, CHANGELOG, BREAKING, version plan | MIT → Apache 2.0; consumer docs for 2.4.2 |
| Tooling | EditorConfig, CodeRabbit, workflows, scripts | CI / agent hygiene |

---

## Table of contents

1. [Preconditions](#1-preconditions)
2. [Breaking / consumer notes](#2-breaking--consumer-notes)
3. [Build, tests, quality](#3-build-tests-quality)
4. [Packaging and publish](#4-packaging-and-publish)
5. [After `master`](#5-after-master)
6. [Go / No-Go](#6-go--no-go)
7. [Database](#7-database)
8. [Blockers and risks](#8-blockers-and-risks)
9. [Recommended work order](#9-recommended-work-order-release-gate)

---

## 1. Preconditions

| # | Item | Status |
|---|---|---|
| P1 | Target version agreed (GitVersion / tag `vX.Y.Z`) | 🟨 inferred `2.4.2`; owner may prefer `2.5.0` via `release/*` Minor for breaking surface |
| P2 | Version plan `docs/RELEASE-PLAN-X.Y.Z.md` filled | ✅ [`RELEASE-PLAN-2.4.2.md`](RELEASE-PLAN-2.4.2.md) (open H1–H2 · M1 · L1–L2) |
| P3 | `docs/TO-DO.md` — no unexpected C/H blockers | ✅ open C/H empty; L3 historical CHANGELOG gap only |
| P4 | Branch policy understood (`CONTRIBUTING.md`) | ✅ owner may target `master`; contributors → `dev` only |

---

## 2. Breaking / consumer notes

| # | Item | Status |
|---|---|---|
| B1 | Consumer-breaking NuGet surface | ✅ documented (SMS contract, masking NS, Telegram enum NS, Apache) |
| B2 | [`docs/BREAKING.md`](BREAKING.md) From 2.4.1 → 2.4.2 | ✅ |
| B3 | `config.nuspec` `releaseNotes` → CHANGELOG / BREAKING | ⬜ still inline historical bullets (#M1) |
| B4 | `docs/CHANGELOG.md` section for target version | ✅ `## v2.4.2` |
| B5 | License MIT → Apache 2.0 | ✅ in BREAKING + CHANGELOG |

---

## 3. Build, tests, quality

| # | Item | Status |
|---|---|---|
| Q1 | `dotnet build` Release | ⬜ local `dotnet` broken here (missing AdvSimd/LSE); run on CI / capable host |
| Q2 | `dotnet test` Release | ⬜ same; plus commit untracked provider/Telegram tests (#H2) |
| Q3 | CI `.NET` green on release path | ⬜ нет PR / tip не на publish path |
| Q4 | SonarCloud / quality gate | ⬜ после PR / push |
| Q5 | Untracked tests committed | ⬜ #H2 |

---

## 4. Packaging and publish

| # | Item | Status |
|---|---|---|
| N1 | `config.nuspec` metadata | ❌ `../LICENSE` missing (#H1); `releaseNotes` not doc-linked (#M1) |
| N2 | Secret `TAGTOKEN` / NuGet publish creds | ⬜ проверить перед publish |
| N3 | Tag + NuGet push from CI | ⬜ нет `v2.4.2` |
| N4 | GitHub Release notes | ⬜ после tag |

---

## 5. After `master`

| # | Item | Status |
|---|---|---|
| A1 | Back-merge `master` → `dev` | ⬜ after merge (workflow / owner) |
| A2 | Hosts consume new package | ⬜ after NuGet |
| A3 | Leftover TO-DO C/H/M/L | 🟨 only L3 (missing CHANGELOG `v2.4.1`) |

---

## 6. Go / No-Go

| # | Item | Status |
|---|---|---|
| G1 | Go / No-Go recorded | 🟨 **No-Go** — H1 pack LICENSE, H2 tests, M1 releaseNotes, CI/PR |
| G2 | Publish blockers cleared | ⬜ H1 · H2 · M1 · Q1–Q4 |

- **Date:** 2026-12-17
- **Notes:** Version plan + BREAKING + CHANGELOG готовы. Blockers: nuspec `LICENSE` path, untracked tests, `releaseNotes` links, нет PR/CI.

---

## 7. Database

| # | Item | Status |
|---|---|---|
| M1 | Schema / seed / migrations | ✅ N/A (library, no DB) |

---

## 8. Blockers and risks

| # | Issue | Recommendation | Status |
|---|---|---|---|
| R1 | nuspec `../LICENSE` missing | Point at `LICENSE.md` before pack (#H1) | ❌ |
| R2 | Untracked tests | Commit provider + Telegram tests (#H2) | ⬜ |
| R3 | Inline nuspec releaseNotes | Link CHANGELOG / BREAKING (#M1) | ⬜ |
| R4 | Stale `origin` remote name | Optional `git remote set-url` (#L2) | 🟨 |
| R5 | Feature volume vs Patch | Owner decide `2.4.2` vs `2.5.0` before tag (#P1) | 🟨 |

---

## 9. Recommended work order (release gate)

- ✅ **1. Version + docs** — `RELEASE-PLAN-2.4.2` + `TO-DO` + CHANGELOG + BREAKING
- ⬜ **2. Pack fixes** — H1 LICENSE path + M1 releaseNotes links
- ⬜ **3. Tests** — commit untracked provider/Telegram tests; green `dotnet test`
- ⬜ **4. PR** — open PR (`BREAKING:` title) → `master` (owner) or `release/*`
- ⬜ **5. Merge + tag** — CI green; merge → `master`; tag / NuGet only after merge

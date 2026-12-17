# Release readiness plan `dev` → `master`

> **Purpose:** checklist before merging into `master` for a NuGet release.
> **Product:** Cross.Messaging
> **Current target:** `2.4.2` (inferred: latest stable `v2.4.1` + develop Patch) · branch `dev` · tip `4ba3001`
> **Version plan:** [`docs/RELEASE-PLAN-2.4.2.md`](RELEASE-PLAN-2.4.2.md) · backlog [`TO-DO.md`](TO-DO.md)
> **Comparison base:** `origin/master` (`v2.4.1` / `b14ffac`) · merge-base `b14ffac`
> **Legend:** ⬜ open · ✅ done · 🟨 partial · ❌ blocker
> **Related:** [`BREAKING.md`](BREAKING.md) · [`CHANGELOG.md`](CHANGELOG.md)
> **Updated:** 2026-12-17
> **Sources:** `git` `origin/master...HEAD` — **14** commits · **72** files · **+2900 / −328**
> **Maintenance:** `node .cursor/skills/release-plan/scripts/release-plan-to-master.mjs --write`
> **Note:** local `origin` → `git@github.com:denis-peshkov/Cross.Messaging.git` (#L2).

**Change summary:** **30** items — ✅ **17** (57%) · 🟨 **5** (17%) · ⬜ **8** (27%) · ❌ **0** (0%)

---

## Change summary

| Metric | Value |
|---|---|
| Commits (`origin/master..HEAD`) | **14** |
| Files | **72** · **+2900 / −328** |
| Working tree | `.cursor/` + skill cache often staged/local; library/docs tip on `dev` |
| Remote branch | `dev` · **no open PR** → `master` |
| Tests | Unit `Category=Unit` **175** passed × net6–10 (local, tip) |
| PR | — |
| CodeRabbit | `2026-12-17` · 5 Major → all closed in version plan (H4–H7 + skip H1 dup) |
| Version-plan open C/H/M/L | **empty** · [`RELEASE-PLAN-2.4.2.md`](RELEASE-PLAN-2.4.2.md) |

| Area | Files (≈) | Role in release |
|---|---|---|
| SMS | providers + DI + `SmsProviderEnum` | Unified providers; `GetProviderKind`; Prostor `login:password`; Messaggio `message_id` |
| Telegram | DI + sender | `AddTelegramSender`; publish codes; 4096 split + template→edit |
| Common / Discord | masking + DTOs | `Common.Masking`; Discord embed scaffold |
| License / pack | `LICENSE.md`, nuspec | Apache 2.0; pack path + releaseNotes summary + doc links |
| docs | BREAKING / CHANGELOG / plans | From 2.4.1→2.4.2 + version plan / to-master |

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
| P1 | Target version agreed (GitVersion / tag `vX.Y.Z`) | 🟨 `2.4.2` (develop Patch); owner may prefer `2.5.0` via `release/*` Minor |
| P2 | Version plan `docs/RELEASE-PLAN-X.Y.Z.md` filled | ✅ [`RELEASE-PLAN-2.4.2.md`](RELEASE-PLAN-2.4.2.md) · open C/H/M/L **empty** |
| P3 | `docs/TO-DO.md` — no unexpected C/H blockers | ✅ C/H empty; L3 historical CHANGELOG `v2.4.1` gap only |
| P4 | Branch policy understood (`CONTRIBUTING.md`) | ✅ owner may target `master`; contributors → `dev` only |

---

## 2. Breaking / consumer notes

| # | Item | Status |
|---|---|---|
| B1 | Consumer-breaking NuGet surface | ✅ documented (SMS contract, masking NS, Telegram enum NS, Apache, Prostor ApiKey) |
| B2 | [`docs/BREAKING.md`](BREAKING.md) From 2.4.1 → 2.4.2 | ✅ |
| B3 | `config.nuspec` `releaseNotes` | ✅ short 2.4.2 summary + CHANGELOG / BREAKING links (#M1) |
| B4 | [`docs/CHANGELOG.md`](CHANGELOG.md) § v2.4.2 | ✅ |
| B5 | License MIT → Apache 2.0 | ✅ |

---

## 3. Build, tests, quality

| # | Item | Status |
|---|---|---|
| Q1 | `dotnet build` (via test host) | ✅ Unit suite builds tip locally |
| Q2 | `dotnet test` Unit | ✅ **175** passed × net6/7/8/9/10 (`Category=Unit`) |
| Q3 | CI `.NET` green on release path | ⬜ нет PR |
| Q4 | SonarCloud / quality gate | ⬜ после PR / push |
| Q5 | Provider/Telegram tests in git | ✅ #H2 |

---

## 4. Packaging and publish

| # | Item | Status |
|---|---|---|
| N1 | `config.nuspec` metadata | ✅ LICENSE.md pack + releaseNotes (#H1 #M1) |
| N2 | Secret `TAGTOKEN` / NuGet publish creds | ⬜ перед publish |
| N3 | Tag + NuGet push from CI | ⬜ нет `v2.4.2` |
| N4 | GitHub Release notes | ⬜ после tag |

---

## 5. After `master`

| # | Item | Status |
|---|---|---|
| A1 | Back-merge `master` → `dev` | ⬜ after merge |
| A2 | Hosts consume new package | ⬜ after NuGet |
| A3 | Leftover TO-DO C/H/M/L | 🟨 only L3 (missing CHANGELOG `v2.4.1`) |

---

## 6. Go / No-Go

| # | Item | Status |
|---|---|---|
| G1 | Go / No-Go recorded | 🟨 **No-Go** until PR + CI green (docs/code gate otherwise ready) |
| G2 | Publish blockers cleared | 🟨 library/docs/pack ready; Q3–Q4 / N2–N4 / PR open |

- **Date:** 2026-12-17
- **Notes:** Version-plan open empty; CR Majors closed; Unit green locally. Remaining: open PR (`BREAKING:` title) → `master` (or `release/*`), CI, then merge + tag.

---

## 7. Database

| # | Item | Status |
|---|---|---|
| DB1 | Schema / seed / migrations | ✅ N/A (library, no DB) |

---

## 8. Blockers and risks

| # | Issue | Recommendation | Status |
|---|---|---|---|
| R1 | nuspec LICENSE path | Fixed (#H1) | ✅ |
| R2 | Untracked tests | Fixed (#H2) | ✅ |
| R3 | Inline nuspec releaseNotes | Fixed (#M1) | ✅ |
| R4 | Stale `origin` remote | Fixed (#L2) | ✅ |
| R5 | Patch vs Minor for breaking surface | Owner decide `2.4.2` vs `2.5.0` (#P1) | 🟨 |
| R6 | No PR / CI yet | Open `BREAKING:` PR; wait green | ⬜ |

---

## 9. Recommended work order (release gate)

- ✅ **1. Version + docs** — plan / TO-DO / CHANGELOG / BREAKING
- ✅ **2. Pack fixes** — LICENSE.md + releaseNotes
- ✅ **3. Tests** — provider/Telegram tests tracked; Unit 175 green locally
- ⬜ **4. PR** — open PR (`BREAKING:` title) → `master` (owner) or `release/*`
- ⬜ **5. Merge + tag** — CI green; merge → `master`; tag / NuGet only after merge

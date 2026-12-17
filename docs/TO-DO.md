# Cross.Messaging — open backlog (`TO-DO`)

Нерешённые пункты вне дельты version plan + кросс-версионные принятые trade-off’ы.

**Id high-water (не переиспользовать ≤):** `C0` `H0` `M0` `L0`

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

---

## Средний (противоречия / баги контрактов)

---

## Низкий (техдолг / несогласованности)

### L3. CHANGELOG missing v2.4.1 section

Published tag `v2.4.1` has no `## v2.4.1` in [`docs/CHANGELOG.md`](CHANGELOG.md) (gap between 2.4.0 and 2.4.2). Backfill from release notes / commit when convenient.

---

## Принято (осознанный trade-off)

- Git tags: never from `dev`; only stable SemVer on `master` / `release/*` / `hotfix/*` (NuGet pre-release on `dev` OK).
- SemVer только через `GitVersion.yml` (без CI override / matrix fallback / `+semver`); `commit-message-incrementing: Disabled`.

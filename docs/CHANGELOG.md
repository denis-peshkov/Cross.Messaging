# Changelog — Cross.Messaging

Published versions: [GitHub Releases](https://github.com/denis-peshkov/Cross.Messaging/releases).

---

## v2.4.0 — 11 Nov 2026

### Library

- Email: added `CheckCertificateRevocation` to `MessagingEmail` (default `true`); applied to MailKit `SmtpClient` before connect.

---

## v2.1.0 — 08 May 2026

### Library

- Email: added configurable `BccRecipients` in `MessagingEmail` section (`Name`, `Email`) for send flows.
- Email API: added priority overloads for `SendAsync(...)` and `SendAsyncWithContentIds(...)`, plus `SendAsync(...)` overloads without attachments.

### Tests

- Tests: added category tags (`Unit`, `Integration`) and expanded service tests for new overloads.
- Documentation: updated README examples for API, categories, and category-based test execution.

---

## v2.0.0 — 05 May 2026

### Library

- Email sender: added `SendAsyncWithContentIds(...)` flow for attachments with custom `Content-ID` mapping.
- Email sender: improved validation for recipient/subject/body parameters and attachment edge cases.

### Packaging

- Dependencies: added `Microsoft.AspNetCore.Http.Abstractions` to project and nuspec dependency groups.

### Tests

- Logging: updated shared `EmailSendLogging` usage and tests for success/error paths.
- Tests: fixed and expanded unit/integration tests; achieved 100% line/branch/method coverage for `Cross.Messaging`.

### Documentation

- Email sender (BREAKING CHANGE): added attachment support in public API (`IFormFile` collections) and implementation.
- Documentation: expanded XML comments for email services and updated README with current API examples.

---

## v1.1.4 — 26 Apr 2026

### Library

- Upgrade dependencies.

---

## v1.1.3 — 26 Apr 2026

### Library

- Upgrade dependencies.

---

## v1.1.2 — 17 Apr 2026

### Library

- Email: added `RecipientOverride` support to override all outgoing recipient addresses when configured.

### Documentation

- Add XML documentation to messaging services.

---

## v1.1.1 — 10 Apr 2026

### Documentation

- README: sample config updated.

---

## v1.1.0 — 10 Apr 2026

### Tests

- Email: shared `EmailSendLogging`; more tests (including SMTP via netDumbster).

### Documentation

- Breaking: appsettings section renamed to `MessagingEmail` (was `NotificationEmail`).
- README / nuspec: repo URL `Cross.Messaging`, sample config updated.

---

## v1.0.0 — 10 Apr 2026

### Library

- Initial version.

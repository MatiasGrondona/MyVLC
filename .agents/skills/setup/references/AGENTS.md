# AGENTS.md

Project guidance for coding agents. Follow referenced skills and runbooks when their domain applies.

## Skills

Resolve project skills under `.agents/skills/<name>/SKILL.md` (tracked in Git). Read the relevant `SKILL.md` before working in its domain.

### Pack skills (default)

- **UI redesign** → `.agents/skills/redesign/SKILL.md`
- **Maintenance & dependency checks/updates** → `.agents/skills/maintenance/SKILL.md`
- **Material 3 Expressive (Compose 1.5.0+ stable)** → `.agents/skills/material3-expressive/SKILL.md` (read before writing, editing, or reviewing Compose UI)
- **Android / KMP module layout** → `.agents/skills/android-module-structure/SKILL.md`
- **Typed error handling (`Result<T, E>`)** → `.agents/skills/android-error-handling/SKILL.md`
- **Android / KMP tests** → `.agents/skills/android-testing/SKILL.md`
- **Drag-and-drop list/grid reordering** → `.agents/skills/reorderable/SKILL.md`
- **App icons** → `.agents/skills/icon-designer/SKILL.md` (coordinates `icon-descriptor` and `icon-maker`) or `.agents/skills/icon-designer-gemini/SKILL.md` (Gemini-specific self-contained direct SVG workflow)
- **Lightbuild builds/CLI** (`project.lightbuild.yaml`) → `.agents/skills/lightbuild-cli/SKILL.md`
- **Gradle → Lightbuild migration** → `.agents/skills/lightbuild-migrate/SKILL.md`
- **Refresh project docs (`AGENTS.md`, `docs/`)** → `.agents/skills/setup/SKILL.md`

### Project-local skills

<!-- Populated by `setup` from important skills installed in this repo's `.agents/skills/`. -->

## Storage

- **`docs/`** — durable authored knowledge (`docs/adr/`, `docs/specs/`, `GLOSSARY.md`; templates in `docs/templates/`).
- **`.res/`** — ephemeral reference inputs; save agent-generated reports, HTML candidates, and previews under `.res/agent-gen/<task>/`. Do not scan `.res/` proactively.
- **`.recycle/`** — cleanup staging folder (never permanently delete files during cleanup; keep `.recycle/` untracked).

## Conventions

- **Web / JS-TS**: Angular/single-HTML conventions in `docs/conventions/web-angular.md`; use `pnpm` per `docs/conventions/pnpm.md`.
- **Windows shell**: use native PowerShell cmdlets with `-LiteralPath`, single-quoted paths, and backtick escaping. Verify resolved absolute targets before recursive deletes or moves.
- **Mockups**: replicate UI elements and layout using native framework components, not colors or theme unless requested.
- **Visuals & verification**: verify affected builds and behavior; report checks, results, and unverified gaps. Show real screenshots/previews for UI work and label proposals. For T3 inline HTML, follow `docs/runbook/t3-results.md`.

## Android & Compose Multiplatform

Apply this section on Android or Compose Multiplatform projects:

- **UI & icons**: Jetpack Compose with Material 3 Expressive (`1.5.0+` stable). Use **Material Symbols** Vector Drawable XMLs in `res/drawable/` with `painterResource`; do not add `material-icons-extended` or `material-icons-core`.
- **Dependencies**: prefer **stable** channels (Material 3 Expressive and Navigation 3 are stable) unless a prerelease API is explicitly needed. Read versions from existing Gradle/Lightbuild files; check or bump via `maintenance`.
- **App IDs & signing**:
  - Release ID: `ar.grondona.<appname>`; debug ID: `ar.grondona.<appname>.debug`.
  - Release signs with the user's private key; debug signs with the debug key. Never commit keystores, keys, or passwords.
  - Without a release key configured, build **debug only**; with a release key present, build **both**.
- **Device testing & APK output**:
  - Use the user's physical phone over wireless debugging (start an emulator only on explicit request). Always install the **debug** build on devices for testing.
  - Output APKs under `<project-root>/.output/<version>/debug/` and `<project-root>/.output/<version>/release/`.
- **Builds & publishing**: preserve Gradle vs Lightbuild (`project.lightbuild.yaml`). Gradle on Windows: `docs/runbook/android-gradle-windows.md`. GitHub Releases publishing (explicit request only): `docs/runbook/android-apk-release.md`.

## Session updates & Git

- Once per development session (not read-only Q&A), add one entry to `CHANGELOG.md` using `docs/templates/CHANGELOG.template.md` (keep the `alpha`/`beta`/`stable` tag unless asked). For Android apps, sync `versionName` (without brackets) and increment `versionCode` once per session.
- Track `.agents/` in Git. Commit completed passing work with conventional messages (`feat:`, `fix:`, `refactor:`, `chore:`). Push only when explicitly instructed; never force-push unless instructed.

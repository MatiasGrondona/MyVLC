# Single lean AGENTS.md + disclosed references

A single root `AGENTS.md` owns shared workflow, storage, conventions, Android/Compose Multiplatform rules, and pointers to default pack skills plus project-local skills populated by `setup`. Templates, build procedures, and platform conventions live behind pointers in `docs/templates/`, `docs/runbook/`, and `docs/conventions/`. The consuming project's existing version catalog, Gradle declarations, or Lightbuild YAML and generated dependency locks own dependency versions; `maintenance` verifies and updates them on request.

## Considered Options

- **Split base + Android (`AGENTS.md` + `AGENTS-Android.md`)** — previously chosen to separate platform rules, but added two-file indirection and duplicated maintenance across `setup` and references. Superseded once `AGENTS.md` was trimmed for modern LLMs.
- **Single lean `AGENTS.md` + disclosed `docs/` (chosen)** — one entry point (~60 lines) covering shared and Android rules concisely, with runbooks/templates/conventions behind pointers in `docs/` and per-project skill pointers tailored by `setup`.
- **Hardcoded versions inline** — rejected as stale cache; use `maintenance` with the project's existing dependency declarations and live release notes.

## Consequences

- Agents only need to read root `AGENTS.md`, then follow pointers into `.agents/skills/<name>/SKILL.md` and `docs/` when the branch applies.
- `AGENTS.md` defaults to referencing only pack skills; `setup` inspects each target repo's `.agents/skills/` and populates `### Project-local skills` with the important skills installed there.
- `CHANGELOG.md` / `TODO.md` formats live as copy-ready templates in `docs/templates/`; root files in the pack repo are live logs only.

## Status

accepted (supersedes split `AGENTS-Android.md` layout)

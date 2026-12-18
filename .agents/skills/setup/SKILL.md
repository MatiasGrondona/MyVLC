---
name: setup
description: Set up or refresh this skill pack's project guidance (AGENTS.md and docs/), launch the interactive HTML skill picker to select and install project skills into .agents/skills/, and update AGENTS.md to reference the most important local skills installed in the target repo. Use when initializing a new project, unpacking the setup bundle, or refreshing project docs and skill pointers.
---

# Setup

Bootstrap or refresh a target project's agent guidance (`AGENTS.md` and `docs/`), let the user pick a skill bundle via the bundled HTML selector, install the chosen skills locally, and tailor `AGENTS.md` to the project's actual `.agents/skills/`.

## 1. Apply `AGENTS.md` and `docs/`

1. Resolve the target project root from the user's request or current workspace. Resolve `references/` relative to this `SKILL.md` (works whether unpacked from a portable zip, installed in `.agents/skills/setup/`, or installed globally).
2. Copy or merge these bundled sources:
   - [references/AGENTS.md](references/AGENTS.md) → `<project>/AGENTS.md`
   - [references/docs/](references/docs/) → `<project>/docs/`, preserving relative paths
3. Leave identical files unchanged. For differing existing files, read both and merge the pack's guidance while preserving project-specific rules, stack choices, build system (Gradle vs Lightbuild), and release versions. Ask only when a real conflict needs a user decision. Keep existing docs that have no bundled counterpart.
4. If the target project still has a legacy `AGENTS-Android.md`, merge any unique project-specific notes from it into `AGENTS.md` and report it for cleanup (move to `.recycle/` or remove on confirmation).
5. If `CHANGELOG.md` or `TODO.md` is missing in a new project, initialize it from the copied `docs/templates/` template. Preserve existing logs.

## 2. Select skills to install (interactive HTML picker)

Skip this stage only if the user explicitly asked to refresh docs without changing installed skills.

1. Present [references/skill-picker.html](references/skill-picker.html) so the user can choose a project preset or toggle individual skills:
   - When T3 inline HTML tools (`html_preview` / `html_render`) are available, follow `docs/runbook/t3-results.md` to render it inline and also link the file path so it can be opened directly in a browser.
   - Otherwise, link `references/skill-picker.html` (or copy it to `.res/agent-gen/setup/skill-picker.html` if needed for easy browser access).
2. **Wait for the user's selection** (either the prompt copied from `skill-picker.html` or an explicit list/preset in chat). Do not bulk-install unselected skills.

## 3. Install selected skills into `.agents/skills/`

Install only the explicitly selected skills into `<project>/.agents/skills/` (project scope, preserving each skill's complete directory including `references/`, `scripts/`, and `templates/`):

- Respect source precedence: standalone sources → official Android (`android skills add <id> --project=<target>`) → third-party collections (`npx.cmd`/`npx` skills CLI with `--skill`, `--copy`, `--yes`, or direct repo folder copy if nested) → `MatiasGrondona/skills` last so your own skills win name conflicts.
- Reuse matching installs, replace conflicting selected skills with the winning source, keep unrelated installed skills untouched, and verify every installed skill has a valid `SKILL.md`.
- Record and report any failed installs without halting independent ones.

## 4. Tailor `AGENTS.md` to installed local skills

Inspect `<project>/.agents/skills/` (reading each skill's `SKILL.md` frontmatter `name` and `description`) and update `<project>/AGENTS.md`:

- Under **`### Pack skills (default)`**, keep pointers aligned with the pack skills actually installed in this project (or note any referenced pack skills not installed).
- Under **`### Project-local skills`**, add concise one-line pointers (`.agents/skills/<name>/SKILL.md`) for the **most important local skills** installed in that repo (e.g., `android-cli`, `navigation-3`, `adaptive`, `edge-to-edge`, `jetpack-compose-performance`, `r8-analyzer`, `android-profiler`, `ponytail`, `unslop`, `code-review`, or domain-specific skills) — skip helper-only or low-signal entries so `AGENTS.md` stays lean.
- Keep `AGENTS.md` concise; preserve the project's build system (Gradle vs Lightbuild) and custom instructions.

## 5. Verify and report

Verify `AGENTS.md`, every bundled `docs/` file, and every installed skill's `SKILL.md`. Report:
- Created, merged, unchanged, and unresolved files.
- Installed, reused, and failed skills.
- Local skills added to `AGENTS.md`.

An unchanged rerun with no new skill selections should make no edits.

## Maintain the bundle

In this pack repository, root `AGENTS.md` and `docs/` are the authoring sources, and `references/skill-picker.html` is the bundled skill selector. Keep `references/AGENTS.md`, `references/docs/`, and `references/skill-picker.html` synced and verified before shipping or packaging `setup/` into a portable zip.

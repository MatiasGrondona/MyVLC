---
name: maintenance
description: Run periodic project maintenance or targeted maintenance tasks: clean up stale docs and settled .res artifacts into .recycle/, check/update project dependencies (Material 3, Navigation 3, AndroidX, and other libraries across stable/prerelease channels), refresh local .agents skills and project docs via setup, audit Android convention drift, and commit changes. Trigger on "maintenance", "clean up project", "update skills and docs", "refresh project setup", "check for updates", "update Material 3", "update Navigation 3", "bump library versions", or "what's the latest version/alpha".
---

# Maintenance

Run a full maintenance pass or only the specific section requested (for example, a targeted library version check does not require running cleanup, `setup`, or committing). Never permanently delete files during cleanup — stage them in `.recycle/` for manual deletion — preserve active work, and report every change and remaining gap.

## 1. Clean up stale docs and `.res` artifacts

- Inspect `.res/agent-gen/` (and settled task folders in `.scratch/`) for generated reports, previews, or exports from already-completed tasks, keeping active references or user-supplied inputs unless told otherwise.
- Inspect `docs/` for obsolete or superseded documentation. Leave active durable docs (`GLOSSARY.md`, active specs, accepted ADRs) in place unless clearly superseded or requested.
- **Do not delete files directly.** Create `<project-root>/.recycle/` if missing and **move** cleanup candidates there, preserving relative paths (e.g., `.recycle/docs/...`, `.recycle/.res/agent-gen/...`) so filenames do not collide and anything can be restored easily.
- Keep `.recycle/` out of Git (verify `.recycle/` is in `.gitignore` or exclude it from staging). Report every moved path and let the user review and delete `.recycle/` manually.
- Follow `AGENTS.md` Windows shell safety rules for file moves.

## 2. Check and update dependencies

- Check used project libraries according to each library's current channel: verify newer **stable** versions for libraries on stable, and for libraries on **alpha/beta/RC**, check whether a **stable** release is now available to graduate to before checking newer prereleases.
- Both **Material 3 Expressive** (`androidx.compose.material3`, stable since `1.5.0`) and **Navigation 3** (`androidx.navigation3`, stable) are stable — prefer stable by default unless a prerelease-only API is required.
- For the full live lookup and update workflow (AndroidX stable/alpha/all-channel indexes, release-notes checks, Gradle/Lightbuild updates), read and follow [references/android-library-updates.md](references/android-library-updates.md).
- Always report findings, breaking/behavioral changes, and proposed channel transitions and wait for confirmation before bumping versions.

## 3. Refresh local skills and project docs

- Update the project's local skills under `.agents/skills/` from their upstream/pack sources (and flag any obsolete or missing skills).
- After local skills are updated, run the `setup` skill (`.agents/skills/setup/SKILL.md`) to refresh `AGENTS.md` and `docs/` while preserving project-specific guidance.

## 4. Audit Android project conventions (Android projects)

- Audit the project for drift against the Android rules in `AGENTS.md` (release/debug app IDs, release/debug signing setup, APK output under `<project-root>/.output/<version>/debug|release`, and `.gitignore` coverage for `.output/`, `.recycle/`, and signing secrets). Report or fix drift without committing any secrets.

## 5. Verify, commit, and ask before pushing

- Verify affected builds, docs links, and `setup` parity after maintenance edits.
- Keep `.recycle/` unstaged/untracked. Commit maintenance changes with conventional commit message(s) once checks pass.
- **Ask the user for permission before pushing to remote** (do not push automatically unless the user already instructed to push in the same request).

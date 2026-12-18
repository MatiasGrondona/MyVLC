# Android & Project Library Updates

Checks official release notes for newer versions of the project's declared libraries — covering both **stable** and **prerelease (alpha/beta/RC)** channels based on each library's current channel — and updates dependency declarations on confirmation.

Both **Material 3 Expressive** (`androidx.compose.material3`, stable since `1.5.0`) and **Navigation 3** (`androidx.navigation3`, stable) have graduated to **stable**. Prefer stable releases by default unless the project explicitly requires a prerelease-only API.

## Source pages

| Purpose | URL |
|---|---|
| Compose Material 3 release notes (includes M3 Expressive, stable) | `https://developer.android.com/jetpack/androidx/releases/compose-material3` |
| Navigation 3 release notes (stable) | `https://developer.android.com/jetpack/androidx/releases/navigation3` |
| All AndroidX libraries — Stable channel index | `https://developer.android.com/jetpack/androidx/versions/stable-channel` |
| All AndroidX libraries — Alpha channel index | `https://developer.android.com/jetpack/androidx/versions/alpha-channel` |
| All AndroidX libraries — All channels index | `https://developer.android.com/jetpack/androidx/versions/all-channel` |
| Any other AndroidX library | `https://developer.android.com/jetpack/androidx/releases/<artifact-name>` |

Always fetch these live — never rely on memorized version numbers. For non-AndroidX dependencies (Kotlin, Compose Multiplatform, third-party Maven/GitHub libraries), check their official release notes, GitHub Releases, or Maven Central metadata using the same channel rules below.

## Channel verification rules

Match the verification target to the channel each declared library currently uses:

- **Library currently on `stable`** (no `-alpha`, `-beta`, or `-rc` suffix):
  - Check only for a newer **stable** release (`Stable Release` column or `stable-channel` index).
  - Do not propose switching a stable library to alpha/beta/RC unless the user explicitly asks for a prerelease API.
- **Library currently on `alpha`, `beta`, or `rc`**:
  - **Check `Stable Release` first.** If a stable version now covers or supersedes the prerelease (for example, `1.5.0-alpha*` → `1.5.0+` stable, or a `navigation3` prerelease → stable), recommend graduating to **stable**.
  - If no suitable stable release exists yet (or a prerelease-only API is still required), check for a newer release in the matching prerelease channel (`rc` / `beta` / `alpha` via the release-notes table or `alpha-channel` / `all-channel`).
- Always flag any proposed channel transition (`alpha → stable`, `rc → stable`, or `stable → alpha`) and explain why before editing.

## Workflow

1. **Inventory declared libraries and their current channels.** Inspect `gradle/libs.versions.toml`, `app/build.gradle.kts` / `build.gradle.kts`, or Lightbuild configuration (`project.lightbuild.yaml`, module `lightbuild.yaml`, and generated `resolved.deps`). Record each checked library's current version and whether it is `stable` or `prerelease` (`alpha`/`beta`/`rc`).

2. **Quick check official release tables / channel indexes.**
   - For AndroidX libraries, read the summary table at the top of each library's release-notes page (`Latest Update | Stable Release | Release Candidate | Beta Release | Alpha Release`), or sweep `stable-channel`, `alpha-channel`, and `all-channel` matching each library's channel rule above.
   - If every checked library is already current for its target channel (and no prerelease library can graduate to stable), report that and stop — no need to read full changelogs.

3. **Inspect changelogs for libraries with updates or channel transitions.**
   - Read the target version's dated changelog section (and skim every intervening version when more than one release behind) to summarize:
     - **API Changes** — renames, removals, parameter changes, or opt-in changes that can break existing code.
     - **New Features** — additions relevant to the project.
     - **Behavioral Changes** — silent behavior shifts worth flagging even without a compile error.

4. **Report findings before editing.** Present a concise table or summary of each library with an available update: `library`, `current version (channel)` → `proposed version (channel)`, and key breaking/behavioral notes. Do not bump versions silently.

5. **On confirmation, update declarations**:
   - Version catalog (`gradle/libs.versions.toml`): update the version string under `[versions]` (and Compose BOM if managed via BOM).
   - Direct Gradle declarations: update version strings in `build.gradle.kts` / `build.gradle`.
   - Lightbuild projects: update module `lightbuild.yaml` dependency coordinates and regenerate `resolved.deps` with `lightbuild resolve` (via `lightbuild-cli`).
   - **Verify per-artifact published versions**: do not assume every artifact in a group shares one version across channels. Check the **Declaring dependencies** snippet on each release-notes page (for example, `material3` and `material3-window-size-class` share the stable release while `material3-adaptive-navigation-suite` may track a different channel, and `androidx.compose.material3.adaptive:*` has its own release notes at `https://developer.android.com/jetpack/androidx/releases/compose-material3-adaptive`).

6. **Build and commit**: verify the affected build passes, then follow `AGENTS.md` version-control rules with a `chore:` conventional commit message (e.g., `chore: update AndroidX dependencies to latest stable`).

# AGENTS-Android.md

This file extends `AGENTS.md` with Android-specific rules. Read the base first; shared workflow, storage, shell, and version-control rules remain there.

## Skills

Before writing, editing, or reviewing Compose UI, read `.agents/skills/material3-expressive/SKILL.md` first, once per session. Reuse that guidance while it remains available in context. Read the following skills only when their branch applies:

- Compose UI: `.agents/skills/android-compose-ui/SKILL.md`.
- Presentation state, actions, events, or ViewModels: `.agents/skills/android-presentation-mvi/SKILL.md`.
- Navigation 3 destinations and back stacks: `.agents/skills/navigation3/SKILL.md`. Use Navigation 3 for new apps.
- Existing Navigation 2 code using `NavController` or `NavHost`: `.agents/skills/android-navigation/SKILL.md`. Read both navigation skills for an explicit migration.
- Settings screens: `.agents/skills/expressive-settings/SKILL.md`.
- Repositories, data sources, DTOs, mapping, or network calls: `.agents/skills/android-data-layer/SKILL.md`.
- Room 3 databases, DAOs, or migrations: `.agents/skills/room3/SKILL.md`.
- DataStore preferences or other small persisted values, including apps without a database: `.agents/skills/datastore/SKILL.md`.
- Dependency injection: `.agents/skills/android-di-koin/SKILL.md`.
- Tests: `.agents/skills/android-testing/SKILL.md`.
- Device testing, Compose evidence, or performance investigation: `.agents/skills/android-validation/SKILL.md`.
- Android tool operations and XML Journeys: `.agents/skills/android-cli/SKILL.md`.
- Runtime profiling: `.agents/skills/android-profiler/SKILL.md`.
- Compose performance diagnosis: `.agents/skills/jetpack-compose-performance/SKILL.md`.
- Release size or keep-rule investigation: `.agents/skills/r8-analyzer/SKILL.md`.
- Modules and project structure: `.agents/skills/android-module-structure/SKILL.md`.
- Gradle-to-Lightbuild migration: `.agents/skills/lightbuild-migrate/SKILL.md`.
- Building, testing, inspecting, or editing a Lightbuild project: `.agents/skills/lightbuild-cli/SKILL.md`.
- User-requested dependency checks or upgrades, or targeted API verification: `.agents/skills/android-library-updates/SKILL.md`, following Dependency versions below.
- Drag-and-drop reordering: `.agents/skills/reorderable/SKILL.md`.
- Adaptive layouts and foldables: `.agents/skills/adaptive/SKILL.md`.
- Window insets and edge-to-edge behavior: `.agents/skills/edge-to-edge/SKILL.md`.
- Error types: `.agents/skills/android-error-handling/SKILL.md`.

## UI

Use Jetpack Compose with Material 3 Expressive for new UI. Use Views only when explicitly requested. Preserve an existing navigation implementation unless migration is part of the task.

Use **Material Symbols** for new UI icons. Download the Android Vector Drawable XML from [Google Fonts](https://fonts.google.com/icons), store it in the module's `res/drawable/`, and load it with `painterResource` in Material 3 `Icon`. Adapt older skill examples accordingly; do not add `material-icons-extended` or `material-icons-core` for new icons. The old Material Icons library is no longer maintained or recommended, per [Android's icon guidance](https://developer.android.com/develop/ui/compose/graphics/images/material).

## Testing

Test changed logic with fakes and exercise the affected happy path on one phone. Expand configurations for affected adaptive, inset, or foldable behavior. Keep the existing test stack; use `testing-setup` only for an explicit infrastructure task.

Use the user's phone over wireless debugging; ask for access when needed and reuse the task's grant. Start an emulator only on explicit request. Follow `android-validation` for pairing, `/sdcard/Debugging/` artifacts, UI evidence, and scoped Journeys or performance work. Its local policy overrides broader upstream defaults.

## Dependency versions

Check dependencies on user request or when the task needs API/compatibility verification. A check reports findings; an upgrade edits declarations only when authorized. Preserve constraints and report proposed channel changes before upgrading.

Prefer stable channels, including Compose Material 3 Expressive, unless a required API needs an experimental or prerelease channel. Verify compatibility through official release notes and resolved dependencies, and explain any non-stable choice.

Read versions from existing Gradle catalogs/declarations or Lightbuild YAML and generated `resolved.deps`; keep version numbers there.

## Session versioning

Once per development session, set `versionName` to the changelog version without brackets and increment the current integer `versionCode`. Update the existing source, including shared Gradle configuration or Lightbuild YAML. Preserve any archive-name linkage and verify the configured output name.

## Builds and publishing

Preserve the chosen build system. Use Lightbuild for `project.lightbuild.yaml` projects and the wrapper for Gradle projects. Default new projects to Kotlin DSL unless Lightbuild is requested; assess requested migrations with `lightbuild-migrate`.

- Lightbuild operations: use `lightbuild-cli`. Track generated `resolved.deps` and validate locked dependencies in CI. Use supported YAML equivalents for architecture guidance.
- Gradle on Windows: `docs/runbook/android-gradle-windows.md`.
- Release APKs: `docs/runbook/android-apk-release.md`. For Lightbuild, substitute target/artifact discovery through `lightbuild-cli`. Publish only on explicit request.

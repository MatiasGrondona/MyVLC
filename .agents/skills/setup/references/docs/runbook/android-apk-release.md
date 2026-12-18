# Android APK release to GitHub Releases

Run this when the user asks for a built APK plus GitHub publishing in the same request.

## Trigger

Build alone stays local. Publish only when the request includes an explicit publish word: `upload`, `publish`, or `release` plus `GitHub` or `releases page`. Without one of those words, stop after the local build and report the APK path(s).

## Steps

### 1. Pick the variant(s)

Locate the application module and its build configuration:

- Follow `AGENTS.md` signing rules: if a `release` signing config/key is present, build **both** debug and release (and publish the signed release APK); if no release signing key is configured yet, build **debug only** and say why.
- If the user explicitly asks to publish `release` but no release signing exists, stop and say signing is missing instead of shipping an unsigned release build.

### 2. Sync the version

Follow `AGENTS.md` session update rules. Reuse the session's version update if it has already happened.

Done when `versionName` matches the changelog (without brackets), the integer `versionCode` has increased once for this session, and any configured archive name is consistent.

### 3. Build

- Gradle on Windows: follow [android-gradle-windows.md](android-gradle-windows.md) and run the selected task(s).
- Lightbuild (`project.lightbuild.yaml`): discover and build targets via `lightbuild-cli`.

Done when the captured build exit code is zero.

### 4. Stage and locate the APK(s)

Place built APKs under the project's output layout per `AGENTS.md`:

- Release: `<project-root>/.output/<versionName>/release/*.apk`
- Debug: `<project-root>/.output/<versionName>/debug/*.apk`

(Copy from `<app-module>/build/outputs/apk/{release,debug}/*.apk` or Lightbuild output if the build config does not write there directly.) Confirm the APK path(s) on disk before publishing.

### 5. Publish with `gh`

Check prerequisites first:

```powershell
gh auth status
git remote -v
```

Use tag `v<versionName>` (for example `v1.2.3-alpha`). Create the release when the tag is new, or attach to the existing one:

```powershell
gh release create "v<versionName>" "<confirmed-apk-path>" --title "v<versionName>" --notes "See CHANGELOG.md for details."
gh release upload "v<versionName>" "<confirmed-apk-path>" --clobber
```

Pick `create` for a new tag, `upload --clobber` when the tag already exists. Never commit or push signing secrets (`keystore`, `*.jks`, passwords, `signing.properties`).

### 6. Report

Reply with the variant(s) built, the local `.output/` APK path(s), and the GitHub release URL.

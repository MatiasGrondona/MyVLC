# Gradle builds from Windows PowerShell

Redirect Gradle output to a file, then read the saved log. Piping `gradlew.bat` output through PowerShell's object pipeline can stall in this environment.

Run from the project root containing `gradlew.bat`. Replace `assembleDebug` with the required task, such as `:app:assembleRelease` when the application module is named `app`:

```powershell
cmd /d /c ".\gradlew.bat assembleDebug --console=plain > build.log 2>&1 < NUL"
$buildExitCode = $LASTEXITCODE
Get-Content -LiteralPath 'build.log' -Tail 25
if ($buildExitCode -ne 0) { throw "Gradle failed with exit code $buildExitCode" }
```

- `cmd /d /c` runs the quoted command using cmd's redirection syntax, with AutoRun commands disabled. PowerShell does not support `< NUL` directly.
- `> build.log 2>&1` saves stdout and stderr in the same log.
- `< NUL` supplies end-of-file on stdin so prompts cannot wait for interactive input.
- Retain Gradle's daemon reuse for normal incremental builds. Use `--no-daemon` for a diagnosed daemon problem or an existing project requirement, and record it when comparing build times. See [Gradle's daemon guidance](https://docs.gradle.org/current/userguide/gradle_daemon.html).
- `--console=plain` disables rich console output.

The build succeeds when `$buildExitCode` is zero. Capture it immediately after `cmd` returns, before displaying the log or running another native command.

If a build stalls, inspect `build.log` and daemon activity before retrying. Run `.\gradlew.bat --stop` when orphaned Gradle daemons are suspected. For small tickets, build and test once at the end, not per slice.

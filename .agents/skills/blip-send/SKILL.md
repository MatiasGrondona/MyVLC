---
name: blip-send
description: Send files or folders to another device using the Blip Windows app via CLI. Use when transferring built APKs or artifacts to a phone/device over Blip (especially when USB/ADB is unavailable), looking up a Blip recipient peer ID, or wiring Blip into Windows launchers/file managers.
---

# Blip Send (Windows CLI)

Send one or more local files or folders to another device using Blip's Windows App Execution Alias (`blip.exe`). Blip forwards CLI transfers to the desktop app and delivers over LAN or the internet (slower than LAN, works remotely).

## Steps

1. **Verify target paths exist** and resolve them to absolute Windows paths (e.g., `Resolve-Path -LiteralPath ...`).
2. **Locate `blip.exe`** via the stable App Execution Alias:
   - `%LOCALAPPDATA%\Microsoft\WindowsApps\blip.exe` (also on `PATH` as `blip.exe`).
   - Use this alias instead of the versioned `C:\Program Files\WindowsApps\BlipStudioInc.BlipApp_<version>_...` path so Blip updates never break the command.
3. **Resolve the recipient `peerId`** (when targeting a specific device such as a phone):
   - Read `%LOCALAPPDATA%\BlipShell\BlipStudioInc.BlipApp_*\suggestions.json`.
   - Match the device in `recipients[]` by `name` (case-insensitive) and read its `peerId` (format `<ownerUserId>:<deviceUuid>`).
   - If the user did not name a recipient and `recipients` has one entry, confirm or use it; if multiple exist and none was named, omit `--peer` so Blip opens its recipient picker, or ask which device to target.
4. **Launch the transfer with `Start-Process`** (pass `--file` before **every** path):
   ```powershell
   $blip = "$env:LOCALAPPDATA\Microsoft\WindowsApps\blip.exe"
   $args = @('--peer', $peerId, '--file', $file1, '--file', $file2)
   Start-Process -FilePath $blip -ArgumentList $args
   ```
   - Multiple `--file` pairs bundle all items into **one** transfer.
   - Omit `'--peer', $peerId` to open Blip's interactive recipient picker with the files attached.
5. **Confirm handoff**: verify the `Blip` process is running (`Get-Process Blip -ErrorAction SilentlyContinue`), report the exact file(s) and recipient name, and prompt the user to accept the transfer on the receiving device if auto-accept is off.

Done when `Start-Process` succeeds, the `Blip` process is alive, and the recipient and file path(s) have been reported to the user.

## Gotchas & CLI Reference

- **Skip `--help` / bare invocation for probing.** Blip's MSIX jpackage runtime lacks `kernel32` in `java.library.path`, so Clikt/Mordant help rendering throws `java.lang.UnsatisfiedLinkError: no kernel32 in java.library.path`. This is only a help-formatter bug — valid transfer invocations with `--file` (and optionally `--peer`) succeed normally.
- **Repeat `--file` per path.** Passing `--file path1 path2` fails; Blip requires `--file path1 --file path2`.
- **Known `LaunchArgs` flags** (from `desktopApp-desktop-*.jar`):
  - `--file <path>` — file or folder to send (repeatable).
  - `--peer <peerId>` — target recipient directly without picking in the UI.
  - `--background` — launch without foregrounding the window.
  - `--delay <seconds>` — delay startup by N seconds.
  - `--share-request <path>` — process a Windows share request file.
  - `--render-api <api>` — override Compose Desktop render API.
- **Finding recipients dynamically (PowerShell)**:
  ```powershell
  Get-ChildItem "$env:LOCALAPPDATA\BlipShell\BlipStudioInc.BlipApp_*\suggestions.json" |
      ForEach-Object { Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json } |
      Select-Object -ExpandProperty recipients
  ```
- **Multi-file wrapper for file managers** (e.g., RustyFiles toolbar button where `{selection}` expands to space-separated paths):
  - Program: `pythonw.exe` (avoids console flash)
  - Arguments (picker): `-c "import sys,subprocess;subprocess.Popen(['blip.exe',*[x for p in sys.argv[1:] for x in ('--file',p)]])" {selection}`
  - Arguments (direct peer): insert `'--peer','<peerId>',` right after `'blip.exe',`.
  - Icon: copy `app\app.ico` from the installed `WindowsApps\BlipStudioInc.BlipApp_*` folder to a non-versioned path so Blip updates do not break the icon path.

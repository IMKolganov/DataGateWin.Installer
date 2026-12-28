# DataGate Installer — notes for Claude

WPF installer (`net10.0-windows`, single-file, self-contained) for the DataGate Windows app. It is a git submodule of `IMKolganov/DataGateWin` (`src/DataGateWin.Installer`). Its main project reuses `DataGateWin.Core` and the app's `Strings.*.xaml` localization (the csproj converts `x:String` to `sys:String` into `obj/` at build time).

## Build

```powershell
dotnet build DataGateWin.Installer.csproj -c Debug
./publish.ps1   # single-file self-contained publish (flags are in the csproj)
```

The full release (engine + app + installer + ZIP) is built from the main repo: `scripts/Build-Release.ps1 -Version X.Y.Z`.

## Behavior that must not regress

- Without a local package it downloads the latest GitHub release ZIP (`DataGateWin.v*.zip`); with a `DataGateWinBuild*` folder beside the installer or in its parent (`LocalBuildPackage`) it installs from there and skips the download. Update mode (`--update`) never uses a local package.
- It stops only `DataGateWin.exe` / `engine.exe` whose path is inside the install directory (`ProcessStopCoordinator`), never other copies.
- Failed deployments roll back; an update package must be newer than the installed build (`InstalledBuild.RequireNewerUpdate`).
- It registers Apps & Features (`HKLM\...\Uninstall\DataGate`), App Paths and shortcuts; uninstall must remove them.
- The installer's assembly/file version must equal the app version (`InstalledBuild.IsSameAsInstaller`). Bump it together with the app (`DataGateWin.Installer.csproj`: `AssemblyVersion`, `FileVersion`).

## UI rules

- WPF, not WinUI: colors are the `*Brush` resources of `MainWindow.xaml`, switched in `MainWindow.ApplyTheme` (light/dark). The holiday look (`NewYearTheme`, Dec–Feb) only overrides that palette and draws snow on `SnowCanvas`, which must stay the **first** child of the root grid so the snow falls behind the content.
- All visible text comes from the shared `Strings.*.xaml` keys, never hard-coded.
- The installer runs elevated (`requireAdministrator`); a non-elevated shell cannot stop or drive it.

## Git

- Work on a branch from `develop`, open a PR into `develop`. After merging, the parent repo has to point at the merged commit.
- Commit, push, merge and release only when the user asks. Never commit secrets.

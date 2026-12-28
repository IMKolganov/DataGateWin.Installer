# AGENTS.md — DataGate Installer

Instructions for AI coding agents. The source of truth is [`CLAUDE.md`](CLAUDE.md) (build, behavior that must not regress, UI rules, git workflow); read it first.

- WPF installer, submodule of `IMKolganov/DataGateWin` at `src/DataGateWin.Installer`.
- Local package detection (`DataGateWinBuild*`), process stopping limited to the install directory and version equality with the app are covered by tests in the main repo (`tests/DataGateWin.Tests`).
- Keep the installer version equal to the app version. Never commit secrets; commit and push only when asked.

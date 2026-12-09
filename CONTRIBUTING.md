# Contributing to Valkyrie (Unity 6 Fork)

Welcome! This repository (`plbogen2/valkyrie`) is an actively maintained Unity 6 LTS fork of [`NPBruce/valkyrie`](https://github.com/NPBruce/valkyrie), providing bug fixes, scenario-authoring improvements, accessibility features, and cross-platform builds.

## Where to Post

- **Bug Reports & Feature Requests**: Open an [Issue](https://github.com/plbogen2/valkyrie/issues) with your Valkyrie version (`4.x`), OS, game type (`MoM` or `D2E`), and reproduction steps (plus `Player.log` or scenario files if relevant).
- **Scenario Authoring, Campaigns & Ideas**: Start a thread in [Discussions](https://github.com/plbogen2/valkyrie/discussions) so creators and players have one central place to share feedback.

## Development Setup

1. **Unity Version**: Install **Unity `6000.6.12f1`** (Unity 6 LTS) and open the `unity/` directory.
2. **Branches**:
   - `master` / `feat/unity6-migration`: active Unity 6 release line (`4.x`).
   - Feature & fix branches should include unit tests where possible.
3. **Upstream Compatibility**: When submitting fixes that also apply to `NPBruce/valkyrie` (`2019.4.41f1`), keep engine-agnostic logic clean so changes can be backported via `workflowScripts/backport.ps1`.

## Testing & Quality Expectations

- Run the **Edit Mode** test suite (`unity/Assets/UnitTests/Editor/`) before opening a pull request and ensure all tests pass with **zero `CS0618` deprecation warnings**.
- For localization updates (`unity/Assets/StreamingAssets/text/`), verify valid CSV quoting (`""` for inner quotes) and keep balanced Unity rich-text tags (`<b>`, `<i>`, `<color=...>`).
- For scenario authoring tools or schema additions, ensure `QuestValidator` and save/load round-trips are covered by tests in `QuestComponentTests.cs`.

## Pull Requests

1. Fork the repository and branch from `master`.
2. Keep each PR focused on a single fix or feature.
3. Describe what changed and include the Edit Mode test count / platform tested in your PR description.

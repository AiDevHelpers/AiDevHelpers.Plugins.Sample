# AiDevHelpers.Plugins.Sample

Two plugins: `Notes` (provides the contract `aidevhelpers.notes`) and `NotesReport` (consumes it).

Provider sample: the Notes plugin, built against the released AiDevHelpers.Plugins packages. The consumer sample waits for contracts.

## Layout

- `src/Notes.Common`: the `INoteStore` contract.
- `src/Notes.Core`: the plugin. `plugin.xml` is the manifest; `README.md` and `CHANGELOG.md` ship in the zip.
- `tests/Notes.Tests`: tests (xunit, AiDevHelpers.Plugins.Testing).
- `scripts`: `get-plugin-packages.ps1` and `pack-plugin.ps1`.
- `feed`: local NuGet feed of the released packages.

## Build

```
pwsh scripts/get-plugin-packages.ps1 -Version 1.0.2-alpha -Destination feed
dotnet test
pwsh scripts/pack-plugin.ps1 -PluginFolder src/Notes.Core -BuildOutput src/Notes.Core/bin/Release/net10.0 -Version 1.0.0 -OutputDir out
```

`-Version` takes digits and dots only. The pack script writes the version and each assembly's SHA-256 into `plugin.xml`.

## Rules

- Reference only released packages, never the Plugins repo's projects.
- Branch work from `wip`. Finished work merges into local `wip`.

## Rules a host follows to skip a plugin

A host skips a plugin that breaks any of these:

- The folder name equals the plugin `Name` (`Notes`).
- `Common` and `Core` assemblies are both listed in `plugin.xml` and both present.
- Manifest `<Tool>` names equal the `GetTools` names and the `[McpServerTool]` names (`notes_list`, `notes_add`).
- Each tool's category is the plugin id (`aidevhelpers.notes`).
- No DLL is in the folder unless it is listed in `plugin.xml` (host-provided DLLs excepted).
- `Sha256` values come from the pack script. Do not edit them by hand.
- `README.md` is present.
- Only the neutral resx (`Strings.resx`) is used. Translations are not loaded.

## Dev loop

```
AiDevHelpers.Host.exe plugins dev add <folder>
```

`<folder>` holds a `Notes\` plugin folder. Tools from dev folders always ask before they run.

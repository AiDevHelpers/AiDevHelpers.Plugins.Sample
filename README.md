# AiDevHelpers.Plugins.Sample

Three plugins: `Notes` (provides the contract `aidevhelpers.notes`), `NotesReport` (consumes it) and `Cookbook` (hosted service, secret setting, settings page).

All are built against the released AiDevHelpers.Plugins packages.

## Layout

- `src/Notes.Common`: the `INoteStore` contract.
- `src/Notes.Core`: the plugin. Its attributes are the source of `plugin.xml`; `README.md` and `CHANGELOG.md` ship in the zip.
- `tests/Notes.Tests`: tests (xunit, AiDevHelpers.Plugins.Testing).
- `scripts`: `get-plugin-packages.ps1`.
- `feed`: local NuGet feed of the released packages.

## Build

```
pwsh scripts/get-plugin-packages.ps1 -Version <AiDevHelpersPluginsVersion in Directory.Packages.props> -Destination feed
dotnet test
```

Building stages each plugin, with a generated `plugin.xml`, under its `obj` folder and writes `artifacts/<Name>-<version>.zip` (`PluginVersion` in the project). The `AiDevHelpers.Plugins.Sdk` package does both.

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
- `plugin.xml` is generated. Do not write or edit one by hand.
- `README.md` is present.
- Only the neutral resx (`Strings.resx`) is used. Translations are not loaded.

## Dev loop

```
AiDevHelpers.Host.exe plugins dev add <folder>
```

`<folder>` holds a `Notes\` plugin folder. Tools from dev folders always ask before they run.

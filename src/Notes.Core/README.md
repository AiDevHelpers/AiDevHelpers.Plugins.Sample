# Notes plugin

Keeps short notes. Two tools:

| Tool | Danger | What it does |
|---|---|---|
| `notes_list` | Safe | Lists the saved notes, oldest first. |
| `notes_add` | Dangerous, Low | Saves a note. |

## Install

1. Open an elevated terminal (Run as administrator).
2. Unzip `Notes-<version>.zip` into `%ProgramData%\AiDevHelpers\plugins\user\Notes`:

   ```
   Expand-Archive .\Notes-<version>.zip -DestinationPath "$env:ProgramData\AiDevHelpers\plugins\user\Notes"
   ```

3. Trust and enable the plugin:

   ```
   AiDevHelpers.Host.exe plugins trust aidevhelpers.notes
   AiDevHelpers.Host.exe plugins enable aidevhelpers.notes
   ```

   `enable` sets request mode, so every call asks first. Use `--mode allow` to stop that.
4. Restart the MCP server.

Trust is by manifest hash. After every new build, run `plugins trust` again, then restart the server.

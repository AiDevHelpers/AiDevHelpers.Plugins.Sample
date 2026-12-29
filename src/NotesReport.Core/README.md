# NotesReport plugin

Reports on the notes of the Notes plugin, through its contract `aidevhelpers.notes` 1.0. Notes must be installed and enabled.

| Tool | Danger | What it does |
|---|---|---|
| `notes_report` | Safe | Counts the notes and lists them. |
| `notes_report_clear` | Dangerous, High | Deletes every listed note. You are asked twice: for the tool, and for the delete in Notes. |

## Install

As for Notes: unzip `NotesReport-<version>.zip` into `%ProgramData%\AiDevHelpers\plugins\user\NotesReport`, then from an elevated terminal:

```
AiDevHelpers.Host.exe plugins trust aidevhelpers.notesreport
AiDevHelpers.Host.exe plugins enable aidevhelpers.notesreport
```

Restart the MCP server.

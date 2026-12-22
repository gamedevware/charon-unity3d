---
name: charon-game-data
description: "Use this skill to read or change game data stored in Charon: items, characters, quests, stats, prices, texts and other documents in .gdjs or .gdmp files. Examples: 'make all swords 10% more expensive', 'add a new hero', 'which quests give this item', 'check game data for errors', 'my change in game data is not visible in the game'. Covers finding, creating, updating, deleting, importing, exporting and validating documents and publishing them to the game. Do NOT use it for changing schemas (document types and their properties) or for C# code that reads game data, see charon-schemas-and-code."
metadata:
  asset: "Charon: Game Data Editor"
  publisher: "GameDevWare"
  asset-version: "2026.4.0"
  skill-version: "1.0.0"
  unity: "2022.3+"
  documentation-url: "https://gamedevware.github.io/charon/"
  support-url: "https://github.com/gamedevware/charon-unity3d/issues"
---

# Work with Charon game data

Charon keeps static game data in one file (`.gdjs` JSON or `.gdmp` MessagePack). Data consists of *documents*, and each document belongs to a *schema* (its type), such as `Item` or `Hero`. The game doesn't read this file directly in most projects: it uses the *game data asset* (`.asset`), which is updated by the `synchronize` operation.

**Never edit `.gdjs`, `.gdmp` or `.asset` files as text.** It skips validation and breaks references and revision hashes.

## How to run operations

Use the first option which is available:

1. **Unity CLI.** The Editor is open and the project has the `com.unity.pipeline` package 1.1 or later. Run `unity command charon <name> --param value` from the project's folder. Check it with `unity command charon list_files`.
2. **C# in the Editor** (Unity AI Assistant). Call public static methods of `GameDevWare.Charon.Editor.Cli.GameDataOperations`. They have the same names in PascalCase, for example `ListDocumentsAsync`, `UpdateDocumentAsync`, `SynchronizeAsync`. All of them except `ListFiles` return a `Task`: never block on it with `.Result` or `.Wait()`, that freezes the Editor. Use `await`, or log the result in a continuation and read it from the Console.
3. **Charon command line**, if the Editor is closed. It works with the `.gdjs` or `.gdmp` file directly, see https://gamedevware.github.io/charon/advanced/command_line.html. The asset used by the game is updated later, by `synchronize` in the Editor.

The first run can take a minute, because the `dotnet-charon` tool is downloaded from NuGet. It needs .NET 8 SDK or later.

## Workflow

1. `list_files`: find the game data. If there are several, pass `--game-data <asset path>` to every command.
2. `list_schemas`, then `get_schema --schema <name>`: learn names and types of properties. Don't guess them.
3. `list_documents` or `find_document`: read current values.
4. Change documents, see below.
5. `validate`: **always run it after changes**. Imports can store an invalid value as empty and still succeed.
6. `synchronize`: publish changes into the asset. Without it the game keeps using old data.
7. Tell the user which documents were changed, with old and new values.

If the user has the Charon editor page open in a browser, ask them to save their work before you start and to reload the page after you finish.

## Commands

| Command | Parameters | Notes |
|---|---|---|
| `list_files` | | `isConnected: true` means that data is stored on a server, see below |
| `list_schemas` | | Id, name and type only |
| `get_schema` | `--schema` | With all properties |
| `list_documents` | `--schema`, `--where`, `--order-by`, `--properties`, `--skip`, `--take` | Returns 50 documents by default |
| `find_document` | `--schema`, `--id` | |
| `create_document` | `--schema`, `--document` | Fails if `Id` is already used |
| `update_document` | `--schema`, `--document` | `Id` is required in the document |
| `delete_document` | `--schema`, `--id` | Check that nothing references it, then run `validate` |
| `import_documents` | `--documents` or `--input-path`, `--mode`, `--schemas` | For changes in many documents |
| `export_documents` | `--output-path`, `--schemas`, `--properties` | Writes a `.json` file |
| `validate` | `--take` | Fails if there are invalid documents |
| `synchronize` | | |

All commands also take `--game-data` and, except `list_files`, `--timeout`.

```bash
unity command charon list_documents --schema Item --where 'GoldValue > 1000 && Name like Relic' --order-by 'GoldValue desc' --properties 'Id,GoldValue'
unity command charon update_document --schema Item --document '{"Id":"Ruby","GoldValue":300}'
unity command charon validate
unity command charon synchronize
```

- Filter operations: `>`, `>=`, `<`, `<=`, `=`, `!=`, `like`. Several filters are separated by ` && `, there is no "or".
- These characters are refused in ids, names and filters: `" % & | < > ^ !` and a backtick. Use `list_documents` with another filter, or an import, to reach such a document. JSON documents may contain any text.

## Update rules

- Omitted properties keep their values.
- **Collections are replaced as a whole.** Documents missing in the new collection are deleted. To change one element, read the document, then send the collection with `{"Id": "..."}` for every element which stays unchanged.
- How to write values of each data type: [references/data-types.md](references/data-types.md).

## Change many documents

Write one import file instead of many `update_document` calls, each call takes seconds. Use a path outside of `Assets`, such as `Temp/charon-import.json`:

```json
{ "Collections": { "Item": [ { "Id": "Ruby", "GoldValue": 300 }, { "Id": "Sapphire", "GoldValue": 350 } ] } }
```

```bash
unity command charon import_documents --input-path Temp/charon-import.json --mode Update
```

Modes: `CreateAndUpdate` (default), `Create`, `Update`, `SafeUpdate`, `Replace`, `Delete`. `Replace` removes documents which are missing in the file, so use it only if the user wants that.

## Game data connected to a server

If `list_files` returns `isConnected: true`, commands change data on the server (`serverAddress`), where the user's team works, and not in the local file. Say this to the user before the first change. `synchronize` downloads the data and overwrites the local file.

If a command fails because the API key is not set, ask the user to select the asset in the Project window, click **Synchronize** in the Inspector window and enter the key there. Never ask them to send the key to you.

## Troubleshooting

| Problem | Solution |
|---|---|
| Unknown command `charon ...` | `com.unity.pipeline` 1.1+ is not installed, or the project has compile errors |
| `Class '...Asset' is not found` | Run `generate_code`, wait for compilation, then `synchronize` |
| `DuplicateUniqueValue` | The `Id` or another unique property is already used |
| The game shows old values | Run `synchronize`. If the game loads the file from `StreamingAssets`, restart Play Mode |
| Timeout | The operation may still finish. Read the document before you repeat a change |

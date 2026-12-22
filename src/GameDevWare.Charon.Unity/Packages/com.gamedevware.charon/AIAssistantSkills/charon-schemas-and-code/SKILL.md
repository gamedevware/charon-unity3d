---
name: charon-schemas-and-code
description: "Use this skill to change the structure of Charon game data or to write C# code that reads it. Examples: 'add a Weight property to items', 'create a new document type for potions', 'load the hero by id in this script', 'show the item name from game data in the UI', 'regenerate game data code', 'let me pick an item in the Inspector'. Covers schemas and their properties, C# code generation, loading game data in Unity and document references in MonoBehaviour scripts. Do NOT use it for changing values of documents, see charon-game-data."
metadata:
  asset: "Charon: Game Data Editor"
  publisher: "GameDevWare"
  asset-version: "2026.4.0"
  skill-version: "1.0.0"
  unity: "2022.3+"
  documentation-url: "https://gamedevware.github.io/charon/"
  support-url: "https://github.com/gamedevware/charon-unity3d/issues"
---

# Charon schemas and generated C# code

A *schema* describes a type of documents, such as `Item`, and its properties. Charon generates C# classes from schemas. A change of a schema has to be followed by code generation, otherwise the code and the data don't match.

## How to run operations

Use the first option which is available:

1. **Unity CLI.** The Editor is open and the project has the `com.unity.pipeline` package 1.1 or later. Run `unity command charon <name> --param value` from the project's folder. Check it with `unity command charon list_files`.
2. **C# in the Editor** (Unity AI Assistant). Call public static methods of `GameDevWare.Charon.Editor.Cli.GameDataOperations`. They have the same names in PascalCase, for example `ListDocumentsAsync`, `UpdateDocumentAsync`, `SynchronizeAsync`. All of them except `ListFiles` return a `Task`: never block on it with `.Result` or `.Wait()`, that freezes the Editor. Use `await`, or log the result in a continuation and read it from the Console.
3. **Charon command line**, if the Editor is closed. It works with the `.gdjs` or `.gdmp` file directly, see https://gamedevware.github.io/charon/advanced/command_line.html. The asset used by the game is updated later, by `synchronize` in the Editor.

The first run can take a minute, because the `dotnet-charon` tool is downloaded from NuGet. It needs .NET 8 SDK or later.

## Change a schema

Schemas are stored as documents of the built-in `Schema` schema, so they are changed with the same commands as other documents.

1. Commit or back up the game data file first. Removing a property or changing its type deletes values in all documents, so do that only if the task needs it, and tell the user what was deleted.
2. `get_schema --schema Item`: get `Id` of the schema and of all its properties.
3. `update_document --schema Schema` with the **complete** `Properties` list. Existing properties are kept with `{"Id": "..."}`; a property missing in the list is removed.
4. Compare `Properties` in the result with step 2. **Unknown ids are ignored without an error**, so a mistyped id deletes the property with its values. If something is missing, restore the file from the backup.
5. `validate`
6. `generate_code`: writes C# files. Unity recompiles scripts and reloads the domain, then the asset is synchronized. The Editor doesn't answer during that: repeat `unity command charon list_files` until it succeeds, then check the Console for compile errors.

Add a `Weight` number to a schema which has two properties. Replace `SCHEMA_ID`, `PROPERTY_1_ID` and `PROPERTY_2_ID` with ids from step 2:

```bash
unity command charon update_document --schema Schema --document '{"Id":"SCHEMA_ID","Properties":[{"Id":"PROPERTY_1_ID"},{"Id":"PROPERTY_2_ID"},{"Name":"Weight","DisplayName":"Weight","DataType":12,"DefaultValue":1.5,"Uniqueness":0,"Requirement":2,"Size":4}]}'
```

Existing documents get `DefaultValue`. Set it for every new property with `Requirement` 2 or 3, or existing documents become invalid.

Create a schema with a reference to `Item`, where `ITEM_SCHEMA_ID` is the id of the `Item` schema:

```bash
unity command charon create_document --schema Schema --document '{"Name":"Potion","DisplayName":"Potions","Type":0,"IdGenerator":0,"Properties":[{"Name":"Id","DisplayName":"Id","DataType":0,"Uniqueness":1,"Requirement":3},{"Name":"Item","DisplayName":"Item","DataType":28,"Uniqueness":0,"Requirement":3,"ReferenceType":{"Id":"ITEM_SCHEMA_ID"}}]}'
```

- `Name` should be a valid C# identifier in PascalCase and singular form. It becomes the class name.
- `Type`: 0 - normal, 1 - component (only embedded in other documents), 2 - settings (exactly one document), 3 - union.
- `DataType`: 0 text, 1 localized text, 5 logical, 8 time, 9 date, 12 number, 13 integer, 18 pick list, 19 multi pick list, 22 document, 23 document collection, 28 reference, 29 reference collection, 35 formula. Types 22, 23, 28 and 29 need `ReferenceType` with `Id` of another schema.
- For pick lists and formulas, copy the format of `Specification` from an existing property, or ask the user to make the property in the Charon editor.

## Read game data in C#

Don't edit generated files, they are overwritten. Extend generated classes with `partial` classes in separate files.

Class names are set per project: read `gameDataClass` in the result of `list_files` and look at the generated files before you write code. Below, `RpgGameData` is the game data class and `RpgGameDataAsset` is its asset.

```csharp
using UnityEngine;

public class ItemPrice : MonoBehaviour
{
    public RpgGameDataAsset gameDataAsset; // assign the .asset file in the Inspector

    private void Start()
    {
        var gameData = this.gameDataAsset.GameData;
        var item = gameData.AllItems.Get("RareAntique"); // null if it is not found
        if (item != null)
        {
            Debug.Log(item.Name + " costs " + item.GoldValue);
        }

        foreach (var hero in gameData.AllHeroes.AsList)
        {
            Debug.Log(hero.Name);
        }
    }
}
```

- `All<Schema>` contains all documents including embedded ones; the collection without `All` contains only root documents.
- Schemas of the settings type are single properties: `gameData.StartingSet`.
- References are resolved: a reference property returns the document itself.
- Documents are read-only. Keep changing state, such as current health, in your own classes.
- To pick a document in the Inspector, use a serialized field of the `GameDevWare.Charon.GameDataDocumentReference` type.

More: https://gamedevware.github.io/charon/gamedata/working_with_csharp_code_7_3.html

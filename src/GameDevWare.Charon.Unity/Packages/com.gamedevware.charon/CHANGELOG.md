# 2026.4.0
- Added AI skills `charon-game-data` and `charon-schemas-and-code` for Unity AI Assistant and coding agents. See "AI Agents" in `README.md`.
- Added `charon` commands for Unity CLI. Requires `com.unity.pipeline` package 1.1 or later, which is optional.
- Added `GameDataOperations` class with operations on game data for AI agents and scripts.
- Added `select` parameter to `CharonCli.ListDocumentsAsync`.
- Failed download of game data during synchronization is now reported in the Console instead of being ignored.
- API key prompt is not shown in batch mode anymore, where it blocked the Editor.
- Error messages of the `dotnet-charon` tool keep their line breaks.

# 2026.3.5
- Local resource server accepts requests only from Charon editor pages opened from Unity. Pages opened from a bookmark or on another address should be re-opened from Unity.
- API keys are now encrypted with AES-256 and HMAC-SHA256 instead of Triple DES. Previously stored API keys are converted on first use.
- Removed usage of internal Unity Editor APIs.
- "Create → Game Data" uses the `Assets` folder if nothing is selected.
- Fixed wrong plugin version displayed in settings and in the asset Inspector window.
- Added `Third-Party Notices.txt` and a list of used external tools and online services in `README.md`.
- Fixed `OnBeforeLoad` extension method of generated asset class never being called. `OnBeforeSave` was called instead of it during loading.
- Generated asset class now keeps previously saved and loaded game data when new data is invalid. `OnAfterSave` is now called after the new data is loaded.
- Generated asset class no longer closes the stream passed to `TryLoad`.
- `FindGameDataDocumentById` of generated asset class now returns `null` for missing documents, and lookup methods no longer fail when game data is not loaded.
- Fixed seeking in `NativeArrayStream` and handling of reloaded game data in the example project.

# 2026.3.4
- Fixed editor start on Unity 6.5
- Fixed `Please use GetAssetPath(EntityId) with the EntityId parameter type instead.` compilation error on Unity 6.5

# 2026.3.2
- Replaced UnityWebRequest to HttpClient for all server API calls inside plugin.

# 2026.3.1
- Fixed HTTP error "Header value contains invalid characters" in the "Connect" function, which was caused by issues with the UnityWebRequest implementation.

# 2025.4.6

- Fixed automatic sizing of Unity Editor windows.
- Updated online synchronization logic to download data into a JSON file instead of directly into a `.asset` file. The JSON file is then re-imported to generate the `.asset` content.

# 2025.4.3

- Use `#if` to hide `SettingsService` to prevent compilation errors in the 2021 editor.
- Update example assets

# 2025.4.1

- Added a plugin version label to the asset Inspector window to assist with troubleshooting and screenshot reporting.
- Ensured that a “Missing .NET SDK” message is logged to the Unity Editor console when the editor fails to start.
- Introduced a Resource Server information endpoint to help identify plugin versions when requesting assets from the Unity Editor.

# 2025.1.2

- Improved example code with additional comments for better clarity.
- Updated `CharonCli.Import/I18NImport` to return an `ImportReport` instance, providing detailed results of the import process.
- Refactored `CharonCli.RunT4Async` by splitting it into two separate methods: `RunT4Async` and `PreprocessT4Async`, improving usability and reducing confusion.
- Fixed an issue in bootstrap `.bat/.sh` scripts where exit codes of invoked tools were not properly checked, causing failures on the first run.
- Enhanced documentation for the `CharonCli` class and reorganized `CharonCliExamples` into multiple files for improved readability.
- Added a `BulkDelete` example in `CharonCliExamples`.
- Updated line endings in generated code to match the default OS format, with customization options available in the `.asset` Inspector window.

# 2025.1.1
## Build Scripts
- Updated `CharonCli` to return `Task` instead of `Promise` for improved asynchronous handling.
- Transitioned `CharonCli` to utilize the auto-updated `dotnet charon` tool, replacing the `GameDevWare.Charon` NuGet package.
- Introduced the `CharonCli.InitGameDataAsync` method for initializing game data files.
- Incorporated a `logsVerbosity` parameter across all `CharonCli` methods to enable log verbosity control.
- Modified all input and output models in `CharonCli` to utilize `JsonObject` or `JObject` when the JSON.NET library is included in the project.
- Expanded `CharonCli` with methods `ImportFromFileAsync`, `ExportToFileAsync`, `I18NImportFromFileAsync`, `I18NExportToFileAsync`, `CreatePatchToFileAsync`, `ApplyPatchFromFileAsync`, `BackupToFileAsync`, and `RestoreFromFileAsync` to facilitate file-based operations.
- Added `CharonCli.I18NImportAsync` and `I18NExportAsync` methods to support handling of localizable data within Unity's build scripts.
- Implemented the `I18NAddLanguageAsync` method to simplify the addition of new languages to game data via Unity's build scripts.
- Introduced a `clearOutputDirectory` flag in `CharonCli.GenerateCSharpCodeAsync` to enable the removal of outdated generated files before adding new ones.
- Added `CharonCli.RunCharonAsync` to execute any command supported by the `dotnet charon` tool.
- Added `CharonCli.RunT4Async` to execute the `dotnet t4` tool.
- Structured all Charon-related activities within `CharonEditorModule`, allowing subscription to `OnGameDataPreSourceCodeGeneration` and `OnGameDataPreSynchronization` events for extending functionality.

## UI
- Introduced a "Create Game Data" window for naming game data files/classes prior to creation.
- Relocated code generation and import settings from ".gdjs/.gdmp" files to ".asset" files, establishing them as the primary assets for game data. All routines now reference these assets instead of ".gdjs/.gdmp" files.
- Implemented a custom `AssetImporter` for ".gdjs/.gdmp" files, featuring a "Reimport" button for these assets.
- Developed a custom property drawer for the `GameDataDocumentReference` type, enabling precise document reference by schema and ID.

## Unity
- Implemented automatic Charon log archiving on a weekly basis with auto-cleanup after one month.
- Added a local HTTP server to serve the project's C# types to "Formulas" and enabled code generation and asset reimport directly from Charon's UI.

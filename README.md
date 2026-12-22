[![openupm](https://img.shields.io/npm/v/com.gamedevware.charon?label=openupm&registry_uri=https://package.openupm.com)](https://openupm.com/packages/com.gamedevware.charon/)

# Introduction

Charon is a versatile plugin tailored for Unity, designed to facilitate data-driven game design
by allowing both developers and game designers to efficiently manage static game data,
like units, items, missions, quests, and other. It provides a user-friendly interface that requires no special skills
for game designers, simplifying the process of data manipulation. For programmers, Charon streamlines
development workflows by generating c# code to load game data seamlessly into the game.

<img width="800" alt="editor ui" src="https://raw.githubusercontent.com/gamedevware/charon/refs/heads/main/docs/assets/editor_screenshot.png"/>  

# Installation

Prerequisites
---------------
Unity Editor plugin uses `dotnet charon` tool, which is a .NET Core application built for [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) and it runs wherever Unity Editor can run.  

The generated code and data do not require any additional dependencies for your game's runtime.  

Installation from OpenUPM (recommended)
---------------------------------------

1. Install the [.NET 8 SDK or later](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) software for your operating system (Windows, MacOS, Linux).
2. Ensure your Unity version is 2022.3.62f3 or later.
3. Open the [OpenUPM](https://openupm.com/packages/com.gamedevware.charon/) page for the plugin.
4. Click the **Manual Installation** button in the upper right corner and follow the instructions.

#### Unity | Installing the Plugin from OpenUPM
[![Installation Video Tutorial](https://img.youtube.com/vi/jJ6KEd4dKuc/0.jpg)](https://www.youtube.com/watch?v=jJ6KEd4dKuc)


Installation from Unity Asset Store
-----------------------------------

1. Install the [.NET 8 SDK or later](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) software for your operating system (Windows, MacOS, Linux).
2. Ensure your Unity version is 2022.3.62f3 or later.
3. Open the [Charon plugin](https://assetstore.unity.com/packages/tools/visual-scripting/game-data-editor-charon-95117) in the Unity Asset Store.
4. Click **Add To My Assets**.
5. Open the Unity Package Manager by navigating to **Window → Package Manager**.
6. Wait for the package manager to populate the list.
7. Select **My Assets** from the dropdown in the top left corner.
8. Select **Charon** from the list and click **Download**. If it’s already downloaded, you will see an **Import** option.

#### Unity | Installing the Plugin from Asset Store
[![Installation Video Tutorial](https://img.youtube.com/vi/_wm1WQmRpmw/0.jpg)](https://www.youtube.com/watch?v=_wm1WQmRpmw)

# External Tools and Online Services

- **.NET SDK.** .NET 8 SDK or later must be installed separately. It is not included in this package.
- **Downloaded tools.** The plugin does its work with the [dotnet-charon](https://www.nuget.org/packages/dotnet-charon) command-line tool. It is not included in this package: the plugin downloads it from [NuGet](https://www.nuget.org/) with the `dotnet tool` command on first use, keeps it up to date, and stores it in the `Library/Charon` folder of your project. The [dotnet-t4](https://www.nuget.org/packages/dotnet-t4) tool is downloaded the same way if you run T4 templates through the plugin.
- **Online service (optional).** Game data can be stored and edited in local files without an account. If you connect a game data file to the [charon.live](https://charon.live/) online service, you need an account and an API key, your game data is stored on that server, and a paid subscription may be required. See the [Terms of Service](https://github.com/gamedevware/charon/blob/main/TERMS_OF_SERVICE.md).
- **API keys.** API keys are stored encrypted in the `Library/Charon/Keys` folder of your project, and the encryption key is stored in Unity's `EditorPrefs`. Neither should be added to version control.
- **Local server.** While the Unity Editor is running, the plugin listens on `127.0.0.1` so that the Charon editor page opened from Unity can list assets, generate source code and publish data. Requests from other web pages are rejected.

# How to Use

<figure>
  
  <figcaption></figcaption>
</figure>

- [Working with the Plugin](https://gamedevware.github.io/charon/unity/overview.html#working-with-the-plugin)

#### Unity | First Steps
[![First Steps](https://img.youtube.com/vi/TIvS8oLQ4Hk/0.jpg)](https://www.youtube.com/watch?v=TIvS8oLQ4Hk)

# Documentation

[Charon Documentation](https://gamedevware.github.io/charon/) • [Unity Plugin Documentation](https://gamedevware.github.io/charon/unity/overview.html)

# Examples
- [Example Project](https://github.com/gamedevware/charon-unity3d/tree/master/src/GameDevWare.Charon.Unity)
- [Editor Extensions](https://github.com/gamedevware/charon-unity3d/tree/master/src/GameDevWare.Charon.Unity/Assets/Editor)
  - [CharonCli -> Bulk Create Documents](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.BulkCreateHeroes.cs)
  - [CharonCli -> Bulk Delete Documents](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.BulkDeleteHeroes.cs)
  - [CharonCli -> Find Document](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.FindHeroById.cs)
  - [CharonCli -> Update Document](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.UpdateHero.cs)
  - [CharonCli -> Create Document](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.CreateHero.cs)
  - [CharonCli -> Delete Document](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.DeleteHero.cs)
  - [CharonCli -> Delete Document By Id](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.DeleteHeroById.cs)
  - [CharonCli -> Export Documents](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ExportHeroes.cs)
  - [CharonCli -> List All Documents](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ListItems.cs)
  - [CharonCli -> List Documents With Criteria](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ListReligiousHeroes.cs)
  - [CharonCli -> Validating Game Data File](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ValidateGameData.cs)  
  - [I18N -> List Translation Languages](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ListTranslationLanguages.cs)
  - [I18N -> Export Localizable Data](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ExportLocalizableData.cs)
  - [I18N -> Add Translation Language](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.AddTranslationLanguage.cs)
  - [I18N -> Import Localizable Data](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.ImportLocalizableData.cs)
  - [T4 -> Preprocess Template](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.PreprocessTemplateIntoGenerator.cs)
  - [T4 -> Run Text Template](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.RunT4Template.cs)
  - [T4 -> Run C# Code Template](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Assets/Editor/CharonExamples/CharonCliExamples.RunT4Template2.cs)

# Change Log
[Change Log](https://github.com/gamedevware/charon-unity3d/blob/master/src/GameDevWare.Charon.Unity/Packages/com.gamedevware.charon/CHANGELOG.md)

# Collaboration

[Discord](https://discord.gg/2quB5vXryd) • [Plugin Issues](https://github.com/gamedevware/charon-unity3d/issues) • [support@gamedevware.com](mailto:support@gamedevware.com)

# License

MIT

[![openupm](https://img.shields.io/npm/v/com.gamedevware.charon?label=openupm&registry_uri=https://package.openupm.com)](https://openupm.com/packages/com.gamedevware.charon/)

# Introduction

Charon is a Unity plugin designed to address common challenges in game  development, such as inefficient management of
static game  data—like skills, items, missions, dialogues, and quests—often handled through
error-prone spreadsheets or manual config files. It provides a  browser-based editing UI that supports the creation of diverse data
structures for any game genre, offering a user-friendly interface for  designers and automated code generation for developers to streamline
workflows. By replacing traditional data management methods with a  structured in-game database, Charon reduces technical overhead, enabling
teams to focus on crafting engaging gameplay experiences.

# Installation

Prerequisites
---------------
Unity plugin uses `dotnet charon` tool, which is a .NET application built for [.NET 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

Installation from OpenUPM (recommended)
---------------------------------------

1. Install the [.NET 8 SDK or later](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) for your operating system.
2. Ensure your Unity version is 2022.3.62f3 or later.
3. Open the [OpenUPM](https://openupm.com/packages/com.gamedevware.charon/) page for the plugin.
4. Click the **Manual Installation** button in the upper right corner and follow the instructions.


Installation from Unity Asset Store
-----------------------------------

1. Install the [.NET 8 SDK or later](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) for your operating system.
2. Ensure your Unity version is 2022.3.62f3 or later.
3. Open the [Charon plugin](https://assetstore.unity.com/packages/tools/visual-scripting/game-data-editor-charon-95117) in the Unity Asset Store.
4. Click **Add To My Assets**.
5. Open the Unity Package Manager by navigating to **Window → Package Manager**.
6. Wait for the package manager to populate the list.
7. Select **My Assets** from the dropdown in the top left corner.
8. Select **Charon** from the list and click **Download**. If it’s already downloaded, you will see an **Import** option.

# External Tools and Online Services

- **.NET SDK.** .NET 8 SDK or later must be installed separately. It is not included in this package.
- **Downloaded tools.** The plugin does its work with the [dotnet-charon](https://www.nuget.org/packages/dotnet-charon) command-line tool. It is not included in this package: the plugin downloads it from [NuGet](https://www.nuget.org/) with the `dotnet tool` command on first use, keeps it up to date, and stores it in the `Library/Charon` folder of your project. The [dotnet-t4](https://www.nuget.org/packages/dotnet-t4) tool is downloaded the same way if you run T4 templates through the plugin.
- **Online service (optional).** Game data can be stored and edited in local files without an account. If you connect a game data file to the [charon.live](https://charon.live/) online service, you need an account and an API key, your game data is stored on that server, and a paid subscription may be required. See the [Terms of Service](https://github.com/gamedevware/charon/blob/main/TERMS_OF_SERVICE.md).
- **API keys.** API keys are stored encrypted in the `Library/Charon/Keys` folder of your project, and the encryption key is stored in Unity's `EditorPrefs`. Neither should be added to version control.
- **Local server.** While the Unity Editor is running, the plugin listens on `127.0.0.1` so that the Charon editor page opened from Unity can list assets, generate source code and publish data. Requests from other web pages are rejected.

# How to Use

- [Working with the Plugin](https://gamedevware.github.io/charon/unity/overview.html#working-with-the-plugin)

# Documentation

[Charon Documentation](https://gamedevware.github.io/charon/) • [Unity Plugin Documentation](https://gamedevware.github.io/charon/unity/overview.html)

# Collaboration

[Discord](https://discord.gg/2quB5vXryd) • [Plugin Issues](https://github.com/gamedevware/charon-unity3d/issues) • [support@gamedevware.com](mailto:support@gamedevware.com)

# License

MIT

Third-party components are listed in the `Third-Party Notices.txt` file.

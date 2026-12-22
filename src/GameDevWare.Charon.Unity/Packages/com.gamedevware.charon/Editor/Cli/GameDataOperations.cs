/*
	Copyright (c) 2025 GameDevWare, Denis Zykov

	Permission is hereby granted, free of charge, to any person obtaining a copy
	of this software and associated documentation files (the "Software"), to deal
	in the Software without restriction, including without limitation the rights
	to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
	copies of the Software, and to permit persons to whom the Software is
	furnished to do so, subject to the following conditions:

	The above copyright notice and this permission notice shall be included in
	all copies or substantial portions of the Software.

	THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
	IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
	FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
	AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
	LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
	OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
	THE SOFTWARE.
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GameDevWare.Charon.Editor.Routines;
using GameDevWare.Charon.Editor.Services.ServerApi;
using GameDevWare.Charon.Editor.Utils;
using JetBrains.Annotations;
using UnityEditor;
using UnityObject = UnityEngine.Object;

#if JSON_NET_3_0_2_OR_NEWER
using JsonObject = Newtonsoft.Json.Linq.JObject;
#else
using GameDevWare.Charon.Editor.Json;
#endif

namespace GameDevWare.Charon.Editor.Cli
{
	/// <summary>
	/// Operations on game data of the current project for AI agents and scripts. In contrast to <see cref="CharonCli"/> these methods accept path
	/// to game data inside the project, use stored API key, never show dialogs and validate their arguments.
	/// All methods should be called from main thread and fail with <see cref="GameDataOperationException"/>.
	/// </summary>
	[PublicAPI]
	public static class GameDataOperations
	{
		public const int DEFAULT_TIMEOUT_SECONDS = 300;

		private const string SCHEMA_SCHEMA_NAME = "Schema";
		private static readonly string[] SchemaSummaryProperties = { "Id", "Name", "DisplayName", "Type", "Description" };

		private class Target
		{
			public GameDataBase Asset;
			public string AssetPath;
			public string FilePath;
			public string Location;
			public string ApiKey;
		}

		/// <summary>
		/// Lists game data assets of the project.
		/// </summary>
		public static IReadOnlyList<GameDataFileInfo> ListFiles()
		{
			return FindGameDataAssets()
				.Select(asset => new GameDataFileInfo {
					AssetPath = AssetDatabase.GetAssetPath(asset),
					FilePath = AssetDatabase.GUIDToAssetPath(asset.settings.gameDataFileGuid),
					GameDataClass = asset.settings.gameDataNamespace + "." + asset.settings.gameDataClassName,
					CodeGenerationPath = asset.settings.codeGenerationPath,
					IsConnected = asset.settings.IsConnected,
					ServerAddress = asset.settings.IsConnected ? asset.settings.serverAddress : null,
					ProjectName = asset.settings.IsConnected ? asset.settings.projectName : null,
					BranchName = asset.settings.IsConnected ? asset.settings.branchName : null,
				})
				.ToList();
		}

		/// <summary>
		/// Lists schemas without their properties. Result has "Collections.Schema" array.
		/// </summary>
		/// <param name="gameData">Path to game data asset or file, e.g. "Assets/GameData.asset". Could be empty if project has only one.</param>
		public static Task<JsonObject> ListSchemasAsync(string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			return RunAsync(gameData, false, cancellation, target => CharonCli.ListDocumentsAsync(target.Location, target.ApiKey, SCHEMA_SCHEMA_NAME,
				configureTool: WithTimeout(timeoutSeconds), select: SchemaSummaryProperties));
		}

		/// <summary>
		/// Gets definition of a schema with all its properties. Result has "Collections.Schema" array with zero or one schema.
		/// </summary>
		/// <param name="schema">Name of the schema.</param>
		/// <param name="gameData">Path to game data asset or file. Could be empty if project has only one.</param>
		public static Task<JsonObject> GetSchemaAsync(string schema, string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			var filters = new[] { new ListFilter("Name", ListFilterOperation.Equal, GameDataOperationArguments.Safe(schema, nameof(schema))) };
			return RunAsync(gameData, false, cancellation, target => CharonCli.ListDocumentsAsync(target.Location, target.ApiKey, SCHEMA_SCHEMA_NAME, filters,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Lists documents. Result has "Collections.{schema}" array.
		/// </summary>
		/// <param name="schema">Name of the schema.</param>
		/// <param name="gameData">Path to game data asset or file. Could be empty if project has only one.</param>
		/// <param name="where">Filters: "GoldValue &gt; 100 &amp;&amp; Id like Sword".</param>
		/// <param name="orderBy">Sorters: "GoldValue desc, Id".</param>
		/// <param name="properties">Comma-separated names of properties to return. All properties are returned by default.</param>
		/// <param name="skip">Number of documents to skip.</param>
		/// <param name="take">Maximum number of documents to return.</param>
		public static Task<JsonObject> ListDocumentsAsync
		(
			string schema,
			string gameData = null,
			string where = null,
			string orderBy = null,
			string properties = null,
			int skip = 0,
			int take = 50,
			int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS,
			CancellationToken cancellation = default
		)
		{
			if (skip < 0 || take <= 0)
			{
				throw new GameDataOperationException(GameDataOperationError.InvalidArgument, "Argument 'skip' can't be negative and 'take' should be greater than zero.");
			}

			GameDataOperationArguments.Safe(schema, nameof(schema));
			var filters = GameDataOperationArguments.ParseFilters(where, nameof(where));
			var sorters = GameDataOperationArguments.ParseSorters(orderBy, nameof(orderBy));
			var select = GameDataOperationArguments.ParseList(properties, nameof(properties));

			return RunAsync(gameData, false, cancellation, target => CharonCli.ListDocumentsAsync(target.Location, target.ApiKey, schema, filters, sorters,
				skip: (uint)skip, take: (uint)take, configureTool: WithTimeout(timeoutSeconds), select: select));
		}

		/// <summary>
		/// Finds a document by its id.
		/// </summary>
		public static Task<JsonObject> FindDocumentAsync(string schema, string id, string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			GameDataOperationArguments.Safe(schema, nameof(schema));
			GameDataOperationArguments.Safe(id, nameof(id));

			return RunAsync(gameData, false, cancellation, target => CharonCli.FindDocumentAsync(target.Location, target.ApiKey, schema, id,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Creates a document.
		/// </summary>
		/// <param name="schema">Name of the schema.</param>
		/// <param name="document">JSON object with properties of the document.</param>
		/// <param name="gameData">Path to game data asset or file. Could be empty if project has only one.</param>
		/// <returns>Created document.</returns>
		public static Task<JsonObject> CreateDocumentAsync(string schema, string document, string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			GameDataOperationArguments.Safe(schema, nameof(schema));
			var documentObject = ParseJsonObject(document, nameof(document));

			return RunAsync(gameData, true, cancellation, target => CharonCli.CreateDocumentAsync(target.Location, target.ApiKey, schema, documentObject,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Updates a document. Omitted properties keep their values, but collections are replaced as a whole.
		/// </summary>
		/// <param name="schema">Name of the schema.</param>
		/// <param name="document">JSON object with "Id" and changed properties of the document.</param>
		/// <param name="gameData">Path to game data asset or file. Could be empty if project has only one.</param>
		/// <returns>Updated document.</returns>
		public static Task<JsonObject> UpdateDocumentAsync(string schema, string document, string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			GameDataOperationArguments.Safe(schema, nameof(schema));
			var documentObject = ParseJsonObject(document, nameof(document));

			return RunAsync(gameData, true, cancellation, target => CharonCli.UpdateDocumentAsync(target.Location, target.ApiKey, schema, documentObject,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Deletes a document by its id.
		/// </summary>
		/// <returns>Deleted document.</returns>
		public static Task<JsonObject> DeleteDocumentAsync(string schema, string id, string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			GameDataOperationArguments.Safe(schema, nameof(schema));
			GameDataOperationArguments.Safe(id, nameof(id));

			return RunAsync(gameData, true, cancellation, target => CharonCli.DeleteDocumentAsync(target.Location, target.ApiKey, schema, id,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Imports documents.
		/// </summary>
		/// <param name="documents">JSON object with documents by schema: { "Collections": { "Item": [ { "Id": "Sword" } ] } }. Specify it or <paramref name="inputPath"/>.</param>
		/// <param name="inputPath">Path to JSON file inside of the project's directory with same content as <paramref name="documents"/>.</param>
		/// <param name="mode">Import mode.</param>
		/// <param name="schemas">Comma-separated names of schemas to import. All schemas are imported by default.</param>
		/// <param name="gameData">Path to game data asset or file. Could be empty if project has only one.</param>
		public static Task<ImportReport> ImportDocumentsAsync
		(
			string documents = null,
			string inputPath = null,
			ImportMode mode = ImportMode.CreateAndUpdate,
			string schemas = null,
			string gameData = null,
			int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS,
			CancellationToken cancellation = default
		)
		{
			if (string.IsNullOrEmpty(documents) == string.IsNullOrEmpty(inputPath))
			{
				throw new GameDataOperationException(GameDataOperationError.InvalidArgument, "Specify either documents or path to a file with documents.");
			}

			var schemaNames = GetSchemaNamesOrAll(schemas);
			if (string.IsNullOrEmpty(inputPath))
			{
				var documentsObject = ParseJsonObject(documents, nameof(documents));
				return RunAsync(gameData, true, cancellation, target => CharonCli.ImportAsync(target.Location, target.ApiKey, schemaNames, documentsObject, mode,
					configureTool: WithTimeout(timeoutSeconds)));
			}

			var inputFullPath = GameDataOperationArguments.GetPathInsideProject(inputPath, "./", nameof(inputPath));
			if (!File.Exists(inputFullPath))
			{
				throw new GameDataOperationException(GameDataOperationError.NotFound, $"File '{inputPath}' is not found.");
			}
			return RunAsync(gameData, true, cancellation, target => CharonCli.ImportFromFileAsync(target.Location, target.ApiKey, schemaNames, mode, inputFullPath,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Exports documents into JSON file.
		/// </summary>
		/// <param name="outputPath">Path to exported file inside of the project's directory. Existing file is overwritten.</param>
		/// <param name="schemas">Comma-separated names of schemas to export. All schemas are exported by default.</param>
		/// <param name="properties">Comma-separated names of properties to export. All properties are exported by default.</param>
		/// <param name="gameData">Path to game data asset or file. Could be empty if project has only one.</param>
		/// <returns>Path to exported file.</returns>
		public static async Task<string> ExportDocumentsAsync
		(
			string outputPath,
			string schemas = null,
			string properties = null,
			string gameData = null,
			int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS,
			CancellationToken cancellation = default
		)
		{
			var outputFullPath = GameDataOperationArguments.GetPathInsideProject(outputPath, "./", nameof(outputPath));
			if (!string.Equals(Path.GetExtension(outputFullPath), ".json", StringComparison.OrdinalIgnoreCase))
			{
				throw new GameDataOperationException(GameDataOperationError.InvalidArgument, "Exported file should have '.json' extension.");
			}

			var schemaNames = GetSchemaNamesOrAll(schemas);
			var propertyNames = GameDataOperationArguments.ParseList(properties, nameof(properties));

			return await RunAsync(gameData, false, cancellation, async target =>
			{
				Directory.CreateDirectory(Path.GetDirectoryName(outputFullPath)!);
				await CharonCli.ExportToFileAsync(target.Location, target.ApiKey, schemaNames, propertyNames, Array.Empty<string>(), ExportMode.Normal, outputFullPath,
					configureTool: WithTimeout(timeoutSeconds)).ConfigureAwait(true);
				return outputPath;
			}).ConfigureAwait(true);
		}

		/// <summary>
		/// Checks game data for errors.
		/// </summary>
		public static Task<ValidationReport> ValidateAsync(string gameData = null, int timeoutSeconds = DEFAULT_TIMEOUT_SECONDS, CancellationToken cancellation = default)
		{
			return RunAsync(gameData, false, cancellation, target => CharonCli.ValidateAsync(target.Location, target.ApiKey, ValidationOptions.AllIntegrityChecks,
				configureTool: WithTimeout(timeoutSeconds)));
		}

		/// <summary>
		/// Generates C# source code. Scripts are recompiled after that, and then game data asset is synchronized.
		/// </summary>
		/// <returns>Path to game data asset.</returns>
		public static Task<string> GenerateSourceCodeAsync(string gameData = null, CancellationToken cancellation = default)
		{
			return RunRoutineAsync(gameData, cancellation, GenerateSourceCodeRoutine.RunInternalAsync);
		}

		/// <summary>
		/// Publishes game data into game data asset, which is used by the game. Downloads game data first if it is connected to a server.
		/// </summary>
		/// <returns>Path to game data asset.</returns>
		public static Task<string> SynchronizeAsync(string gameData = null, CancellationToken cancellation = default)
		{
			return RunRoutineAsync(gameData, cancellation, SynchronizeAssetsRoutine.RunInternalAsync);
		}

		private static async Task<string> RunRoutineAsync(string gameData, CancellationToken cancellation, Func<string[], Action<string, float>, CancellationToken, ICollection<string>, Task> routine)
		{
			return await RunAsync(gameData, false, cancellation, async target =>
			{
				var failures = new List<string>();
				await routine(new[] { target.AssetPath }, null, cancellation, failures).ConfigureAwait(true);
				if (failures.Count > 0)
				{
					throw new GameDataOperationException(GameDataOperationError.Failed, string.Join("\n", failures.Select(GameDataOperationArguments.GetToolErrorMessage)));
				}
				return target.AssetPath;
			}).ConfigureAwait(true);
		}
		private static async Task<T> RunAsync<T>(string gameData, bool isChanging, CancellationToken cancellation, Func<Target, Task<T>> operation)
		{
			var target = ResolveTarget(gameData);
			try
			{
				return await CharonEditorModule.Instance.Routines.Schedule(async () =>
				{
					var result = await operation(target).ConfigureAwait(true);
					if (isChanging && !target.Asset.settings.IsConnected)
					{
						AssetDatabase.ImportAsset(target.FilePath);
					}
					return result;
				}, cancellation).ConfigureAwait(true);
			}
			catch (InvalidOperationException toolError) // thrown by CharonCli when exit code is not zero
			{
				var message = GameDataOperationArguments.GetToolErrorMessage(toolError.Unwrap().Message);
				var isNotFound = message.EndsWith("Process exit code: 4.", StringComparison.Ordinal) || message.Contains("[ResourceNotFound]");
				throw new GameDataOperationException(isNotFound ? GameDataOperationError.NotFound : GameDataOperationError.Failed, message, toolError);
			}
		}
		private static Target ResolveTarget(string gameData)
		{
			var asset = FindGameDataAsset(gameData);
			var settings = asset.settings;
			var target = new Target {
				Asset = asset,
				AssetPath = AssetDatabase.GetAssetPath(asset),
				FilePath = AssetDatabase.GUIDToAssetPath(settings.gameDataFileGuid),
			};

			if (string.IsNullOrEmpty(target.FilePath) || !File.Exists(target.FilePath))
			{
				throw new GameDataOperationException(GameDataOperationError.NotFound, $"Game data file of '{target.AssetPath}' asset is not found.");
			}

			if (!settings.IsConnected)
			{
				target.Location = Path.GetFullPath(target.FilePath);
				target.ApiKey = string.Empty;
				return target;
			}

			target.Location = settings.MakeDataSourceUrl().OriginalString;
			target.ApiKey = CharonEditorModule.Instance.KeyCryptoStorage.GetKey(new Uri(new Uri(settings.serverAddress), "/" + settings.projectId));
			if (string.IsNullOrEmpty(target.ApiKey))
			{
				throw new GameDataOperationException(GameDataOperationError.ApiKeyRequired,
					$"API key for project '{settings.projectName}' at '{settings.serverAddress}' is not set. " +
					$"Ask the user to select '{target.AssetPath}' in the Project window, click 'Synchronize' in the Inspector window and enter the API key.");
			}
			return target;
		}
		private static GameDataBase FindGameDataAsset(string gameData)
		{
			if (!string.IsNullOrWhiteSpace(gameData))
			{
				var path = gameData.Trim().Replace('\\', '/');
				var asset = GameDataAssetUtils.GetAssociatedGameDataAsset(AssetDatabase.LoadAssetAtPath<UnityObject>(path));
				if (asset != null)
				{
					return asset;
				}
			}

			var assets = FindGameDataAssets();
			if (assets.Count == 1 && string.IsNullOrWhiteSpace(gameData))
			{
				return assets[0];
			}

			var paths = string.Join(", ", assets.Select(AssetDatabase.GetAssetPath));
			if (assets.Count == 0)
			{
				throw new GameDataOperationException(GameDataOperationError.NotFound, "The project has no game data. It could be created with 'Assets -> Create -> Game Data' menu.");
			}
			if (string.IsNullOrWhiteSpace(gameData))
			{
				throw new GameDataOperationException(GameDataOperationError.InvalidArgument, $"The project has several game data assets, specify one of them: {paths}.");
			}
			throw new GameDataOperationException(GameDataOperationError.NotFound, $"There is no game data at '{gameData}'. Available game data: {paths}.");
		}
		private static List<GameDataBase> FindGameDataAssets()
		{
			return AssetDatabase.FindAssets("t:" + nameof(GameDataBase))
				.Select(AssetDatabase.GUIDToAssetPath)
				.Distinct()
				.Select(AssetDatabase.LoadAssetAtPath<GameDataBase>)
				.Where(asset => asset != null && asset.settings != null)
				.ToList();
		}
		private static string[] GetSchemaNamesOrAll(string schemas)
		{
			var schemaNames = GameDataOperationArguments.ParseList(schemas, nameof(schemas));
			return schemaNames.Length == 0 ? new[] { "*" } : schemaNames;
		}
		private static JsonObject ParseJsonObject(string json, string argumentName)
		{
			try
			{
#if JSON_NET_3_0_2_OR_NEWER
				return JsonObject.Parse(json ?? string.Empty);
#else
				return (JsonObject)JsonValue.Parse(json ?? string.Empty);
#endif
			}
			catch (Exception parseError)
			{
				throw new GameDataOperationException(GameDataOperationError.InvalidArgument, $"Argument '{argumentName}' should be a JSON object. {parseError.Message}", parseError);
			}
		}
		private static Action<ToolRunOptions> WithTimeout(int timeoutSeconds)
		{
			return options => options.ExecutionTimeout = TimeSpan.FromSeconds(timeoutSeconds);
		}
	}
}

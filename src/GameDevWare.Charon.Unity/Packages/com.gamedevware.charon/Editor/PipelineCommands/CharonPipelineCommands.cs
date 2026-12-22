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
using System.Linq;
using System.Threading.Tasks;
using GameDevWare.Charon.Editor.Cli;
using GameDevWare.Charon.Editor.Services.ServerApi;
using Newtonsoft.Json.Linq;
using Unity.Pipeline.Commands;

// ReSharper disable UnusedMember.Global
namespace GameDevWare.Charon.Editor.PipelineCommands
{
	/// <summary>
	/// Commands for Unity CLI, e.g. "unity command charon list_files". Compiled only if Unity Pipeline package is installed.
	/// Names of commands and parameters are used by AI skills and user's scripts, don't rename them.
	/// </summary>
	internal static class CharonPipelineCommands
	{
		private const string Group = "charon";

		[CliGroupCommand(Group, "List game data assets of the project.", Effect = CommandEffect.ReadOnly)]
		internal static ExitCode ListFiles(CommandContext cmd)
		{
			foreach (var file in GameDataOperations.ListFiles())
			{
				cmd.Result.WriteRecord(new {
					assetPath = file.AssetPath,
					filePath = file.FilePath,
					gameDataClass = file.GameDataClass,
					codeGenerationPath = file.CodeGenerationPath,
					isConnected = file.IsConnected,
					serverAddress = file.ServerAddress,
					projectName = file.ProjectName,
					branchName = file.BranchName
				});
			}
			return ExitCode.Success;
		}

		[CliGroupCommand(Group, "List schemas (document types) of game data without their properties.", Effect = CommandEffect.ReadOnly)]
		internal static Task<ExitCode> ListSchemas
		(
			CommandContext cmd,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				WriteDocuments(cmd, await GameDataOperations.ListSchemasAsync(gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true));
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Get a schema with definitions of all its properties.", Effect = CommandEffect.ReadOnly)]
		internal static Task<ExitCode> GetSchema
		(
			CommandContext cmd,
			[CliArg("schema", "Name of the schema.", Required = true)] string schema,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				var schemas = GetDocuments(await GameDataOperations.GetSchemaAsync(schema, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true)).ToList();
				if (schemas.Count == 0)
				{
					cmd.Log.Error($"Schema '{schema}' is not found. Run 'charon list_schemas' to get names of schemas.");
					return ExitCode.NotFound;
				}
				cmd.Result.Write(schemas[0]);
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "List documents of a schema.", Effect = CommandEffect.ReadOnly)]
		internal static Task<ExitCode> ListDocuments
		(
			CommandContext cmd,
			[CliArg("schema", "Name of the schema.", Required = true)] string schema,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("where", "Filters, such as: GoldValue > 100 && Id like Sword")] string where = null,
			[CliArg("order-by", "Sorters, such as: GoldValue desc, Id")] string orderBy = null,
			[CliArg("properties", "Comma-separated names of properties to return. All by default.")] string properties = null,
			[CliArg("skip", "Number of documents to skip.")] int skip = 0,
			[CliArg("take", "Maximum number of documents to return.")] int take = 50,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				WriteDocuments(cmd, await GameDataOperations.ListDocumentsAsync(schema, gameData, where, orderBy, properties, skip, take, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true));
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Get a document by its id.", Effect = CommandEffect.ReadOnly)]
		internal static Task<ExitCode> FindDocument
		(
			CommandContext cmd,
			[CliArg("schema", "Name of the schema.", Required = true)] string schema,
			[CliArg("id", "Id of the document.", Required = true)] string id,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				cmd.Result.Write(await GameDataOperations.FindDocumentAsync(schema, id, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true));
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Create a document. Returns the created document.", Effect = CommandEffect.Additive)]
		internal static Task<ExitCode> CreateDocument
		(
			CommandContext cmd,
			[CliArg("schema", "Name of the schema.", Required = true)] string schema,
			[CliArg("document", "JSON object with properties of the document.", Required = true)] string document,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				cmd.Result.Write(await GameDataOperations.CreateDocumentAsync(schema, document, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true));
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Update a document. Omitted properties keep their values, collections are replaced as a whole. Returns the updated document.", Effect = CommandEffect.Destructive)]
		internal static Task<ExitCode> UpdateDocument
		(
			CommandContext cmd,
			[CliArg("schema", "Name of the schema.", Required = true)] string schema,
			[CliArg("document", "JSON object with Id and changed properties of the document.", Required = true)] string document,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				cmd.Result.Write(await GameDataOperations.UpdateDocumentAsync(schema, document, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true));
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Delete a document by its id. Returns the deleted document.", Effect = CommandEffect.Destructive)]
		internal static Task<ExitCode> DeleteDocument
		(
			CommandContext cmd,
			[CliArg("schema", "Name of the schema.", Required = true)] string schema,
			[CliArg("id", "Id of the document.", Required = true)] string id,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				cmd.Result.Write(await GameDataOperations.DeleteDocumentAsync(schema, id, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true));
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Create, update, replace or delete many documents at once. Invalid values may be imported as empty, run validate after it.", Effect = CommandEffect.Destructive)]
		internal static Task<ExitCode> ImportDocuments
		(
			CommandContext cmd,
			[CliArg("documents", "JSON object with documents by schema: {\"Collections\":{\"Item\":[{\"Id\":\"Sword\"}]}}. Pass it or input-path.")] string documents = null,
			[CliArg("input-path", "Path to a JSON file inside of the project with same content as documents.")] string inputPath = null,
			[CliArg("mode", "Import mode.")] ImportMode mode = ImportMode.CreateAndUpdate,
			[CliArg("schemas", "Comma-separated names of schemas to import. All by default.")] string schemas = null,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				var report = await GameDataOperations.ImportDocumentsAsync(documents, inputPath, mode, schemas, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true);
				var changes = report.Changes ?? Array.Empty<ImportReportDocumentChange>();
				cmd.Result.Write(new {
					changes = changes.Select(change => new {
						schema = change.SchemaName,
						id = change.Id,
						newId = change.NewId,
						status = change.Status.ToString(),
						comment = change.Comment,
						errors = ToErrors(change.Errors)
					}).ToList()
				});
				if (!report.HasErrors)
				{
					return ExitCode.Success;
				}
				cmd.Log.Error("Some documents have errors, see 'errors' of 'changes' in the result.");
				return ExitCode.Failed;
			});
		}

		[CliGroupCommand(Group, "Export documents into a JSON file inside of the project. Existing file is overwritten.", Effect = CommandEffect.Destructive)]
		internal static Task<ExitCode> ExportDocuments
		(
			CommandContext cmd,
			[CliArg("output-path", "Path to the exported .json file inside of the project.", Required = true)] string outputPath,
			[CliArg("schemas", "Comma-separated names of schemas to export. All by default.")] string schemas = null,
			[CliArg("properties", "Comma-separated names of properties to export. All by default.")] string properties = null,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				var path = await GameDataOperations.ExportDocumentsAsync(outputPath, schemas, properties, gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true);
				cmd.Result.Write(new { path });
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Check game data for errors. Fails if there are any.", Effect = CommandEffect.ReadOnly)]
		internal static Task<ExitCode> Validate
		(
			CommandContext cmd,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("take", "Maximum number of invalid documents to return.")] int take = 50,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				var report = await GameDataOperations.ValidateAsync(gameData, ToSeconds(timeoutInSeconds), cmd.CancellationToken).ConfigureAwait(true);
				var records = (report.Records ?? Array.Empty<ValidationRecord>()).Where(record => record.Errors != null && record.Errors.Length > 0).ToList();
				cmd.Result.Write(new {
					isValid = records.Count == 0,
					invalidDocuments = records.Count,
					records = records.Take(take).Select(record => new { schema = record.SchemaName, id = record.Id, errors = ToErrors(record.Errors) }).ToList()
				});
				if (records.Count == 0)
				{
					return ExitCode.Success;
				}
				cmd.Log.Error($"Game data has {records.Count} invalid document(s), see 'records' in the result.");
				return ExitCode.Failed;
			});
		}

		[CliGroupCommand(Group, "Generate C# source code for schemas. Run it after schemas are changed. Scripts are recompiled and the game data asset is synchronized after that.", Effect = CommandEffect.Destructive, MayReloadDomain = true)]
		internal static Task<ExitCode> GenerateCode
		(
			CommandContext cmd,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				var assetPath = await GameDataOperations.GenerateSourceCodeAsync(gameData, cmd.CancellationToken).ConfigureAwait(true);
				cmd.Result.Write(new { assetPath });
				return ExitCode.Success;
			});
		}

		[CliGroupCommand(Group, "Publish game data into the asset used by the game. Run it after documents are changed. Overwrites the local file if game data is connected to a server.", Effect = CommandEffect.Destructive)]
		internal static Task<ExitCode> Synchronize
		(
			CommandContext cmd,
			[CliArg("game-data", "Path to game data asset or file. Can be omitted if the project has only one.")] string gameData = null,
			[CliArg("timeout", "Timeout in seconds.")] double timeoutInSeconds = GameDataOperations.DEFAULT_TIMEOUT_SECONDS
		)
		{
			return RunAsync(cmd, async () =>
			{
				var assetPath = await GameDataOperations.SynchronizeAsync(gameData, cmd.CancellationToken).ConfigureAwait(true);
				cmd.Result.Write(new { assetPath });
				return ExitCode.Success;
			});
		}

		private static async Task<ExitCode> RunAsync(CommandContext cmd, Func<Task<ExitCode>> command)
		{
			try
			{
				return await command().ConfigureAwait(true);
			}
			catch (GameDataOperationException operationError)
			{
				cmd.Log.Error(operationError.Message);
				switch (operationError.Error)
				{
					case GameDataOperationError.InvalidArgument: return ExitCode.InvalidUsage;
					case GameDataOperationError.NotFound: return ExitCode.NotFound;
					default: return ExitCode.Failed;
				}
			}
		}
		private static IEnumerable<JToken> GetDocuments(JObject listResult)
		{
			// { "Collections": { "<schema>": [ <documents> ] } }
			return listResult["Collections"]?.Children<JProperty>().SelectMany(collection => collection.Value.Children()) ?? Enumerable.Empty<JToken>();
		}
		private static void WriteDocuments(CommandContext cmd, JObject listResult)
		{
			foreach (var document in GetDocuments(listResult))
			{
				cmd.Result.WriteRecord(document);
			}
		}
		private static object ToErrors(ValidationError[] errors)
		{
			return (errors ?? Array.Empty<ValidationError>()).Select(error => new { path = error.Path, message = error.Message, code = error.Code }).ToList();
		}
		private static int ToSeconds(double timeoutInSeconds)
		{
			return (int)Math.Max(1, Math.Min(timeoutInSeconds, TimeSpan.FromDays(1).TotalSeconds)); // detached jobs have infinite timeout
		}
	}
}

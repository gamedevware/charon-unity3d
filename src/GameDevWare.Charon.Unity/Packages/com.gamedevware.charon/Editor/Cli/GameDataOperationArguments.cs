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

namespace GameDevWare.Charon.Editor.Cli
{
	/// <summary>
	/// Parses and validates arguments which are received from AI agents and scripts.
	/// </summary>
	internal static class GameDataOperationArguments
	{
		// On Windows the tool is started by cmd.exe, which gives a special meaning to these characters even inside of quotes.
		private const string UNSAFE_CHARACTERS = "\"%&|<>^!`";

		private static readonly Dictionary<string, ListFilterOperation> FilterOperations = new Dictionary<string, ListFilterOperation>(StringComparer.OrdinalIgnoreCase) {
			{ ">", ListFilterOperation.GreaterThan },
			{ ">=", ListFilterOperation.GreaterThanOrEqual },
			{ "<", ListFilterOperation.LessThan },
			{ "<=", ListFilterOperation.LessThanOrEqual },
			{ "=", ListFilterOperation.Equal },
			{ "==", ListFilterOperation.Equal },
			{ "!=", ListFilterOperation.NotEqual },
			{ "<>", ListFilterOperation.NotEqual },
			{ "GreaterThan", ListFilterOperation.GreaterThan },
			{ "GreaterThanOrEqual", ListFilterOperation.GreaterThanOrEqual },
			{ "LessThan", ListFilterOperation.LessThan },
			{ "LessThanOrEqual", ListFilterOperation.LessThanOrEqual },
			{ "Equal", ListFilterOperation.Equal },
			{ "NotEqual", ListFilterOperation.NotEqual },
			{ "Like", ListFilterOperation.Like },
			{ "In", ListFilterOperation.In },
		};

		/// <summary>
		/// Checks that value could be safely passed as command line argument.
		/// </summary>
		public static string Safe(string value, string argumentName)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw Invalid($"Argument '{argumentName}' can't be empty.");
			}
			if (value.Any(c => char.IsControl(c) || UNSAFE_CHARACTERS.IndexOf(c) >= 0))
			{
				throw Invalid($"Argument '{argumentName}' contains a control character or one of unsupported characters: {UNSAFE_CHARACTERS}");
			}
			if (value.StartsWith("-", StringComparison.Ordinal) && !decimal.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _))
			{
				throw Invalid($"Argument '{argumentName}' can't start with '-'.");
			}
			if (value.EndsWith("\\", StringComparison.Ordinal))
			{
				throw Invalid($"Argument '{argumentName}' can't end with '\\'.");
			}
			return value;
		}

		/// <summary>
		/// Parses comma-separated list.
		/// </summary>
		public static string[] ParseList(string value, string argumentName)
		{
			return (value ?? string.Empty)
				.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				.Select(item => Safe(item.Trim(), argumentName))
				.ToArray();
		}

		/// <summary>
		/// Parses filters: "GoldValue &gt; 100 &amp;&amp; Name like Sword".
		/// </summary>
		public static List<ListFilter> ParseFilters(string value, string argumentName)
		{
			var filters = new List<ListFilter>();
			if (string.IsNullOrWhiteSpace(value))
			{
				return filters;
			}

			foreach (var expression in value.Split(new[] { " && " }, StringSplitOptions.None))
			{
				var parts = expression.Trim().Split(new[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length != 3 || !FilterOperations.TryGetValue(parts[1], out var operation))
				{
					throw Invalid($"Invalid filter '{expression.Trim()}' in '{argumentName}'. Expected 'Property Operation Value', where operation is one of: {string.Join(" ", FilterOperations.Keys)}. " +
						"Separate several filters with ' && '.");
				}

				var filterValue = parts[2].Trim();
				if (filterValue.Length >= 2 && (filterValue[0] == '"' || filterValue[0] == '\'') && filterValue[filterValue.Length - 1] == filterValue[0])
				{
					filterValue = filterValue.Substring(1, filterValue.Length - 2);
				}
				filters.Add(new ListFilter(Safe(parts[0], argumentName), operation, Safe(filterValue, argumentName)));
			}
			return filters;
		}

		/// <summary>
		/// Parses sorters: "GoldValue desc, Id".
		/// </summary>
		public static List<ListSorter> ParseSorters(string value, string argumentName)
		{
			var sorters = new List<ListSorter>();
			foreach (var expression in ParseList(value, argumentName))
			{
				var parts = expression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				var direction = parts.Length > 1 ? parts[1].ToUpperInvariant() : "ASC";
				if (parts.Length > 2 || (direction != "ASC" && direction != "DESC"))
				{
					throw Invalid($"Invalid sorter '{expression}' in '{argumentName}'. Expected 'Property' or 'Property desc'.");
				}
				sorters.Add(new ListSorter(parts[0], direction == "DESC" ? ListSorterDirection.Descending : ListSorterDirection.Ascending));
			}
			return sorters;
		}

		/// <summary>
		/// Converts path to full path and checks that it is inside of project's directory.
		/// </summary>
		public static string GetPathInsideProject(string path, string projectDirectory, string argumentName)
		{
			Safe(path, argumentName);

			var projectRoot = Path.GetFullPath(projectDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
			var fullPath = Path.GetFullPath(Path.Combine(projectRoot, path));
			if (!fullPath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
			{
				throw Invalid($"Path '{path}' in '{argumentName}' should be inside of the project's directory.");
			}
			return fullPath;
		}

		/// <summary>
		/// Removes stack trace from tool's error output.
		/// </summary>
		public static string GetToolErrorMessage(string toolError)
		{
			var lines = (toolError ?? string.Empty).Split('\n')
				.Select(line => line.TrimEnd())
				.Where(line => line.Length > 0 && !line.StartsWith("   at ", StringComparison.Ordinal) && !line.StartsWith("--- ", StringComparison.Ordinal));
			return string.Join("\n", lines);
		}

		private static GameDataOperationException Invalid(string message)
		{
			return new GameDataOperationException(GameDataOperationError.InvalidArgument, message);
		}
	}
}

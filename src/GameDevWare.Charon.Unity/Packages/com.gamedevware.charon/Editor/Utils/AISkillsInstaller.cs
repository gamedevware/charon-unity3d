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

namespace GameDevWare.Charon.Editor.Utils
{
	/// <summary>
	/// Copies AI skills of this package into folders where coding agents look for them.
	/// Unity AI Assistant finds skills in the package by itself.
	/// </summary>
	internal static class AISkillsInstaller
	{
		public const string SKILLS_DIRECTORY_NAME = "AIAssistantSkills";

		public static readonly string[] AgentSkillDirectories = { ".agents/skills", ".claude/skills" };

		/// <summary>
		/// Installs or updates skills. Only directories with names of package's skills are replaced.
		/// </summary>
		/// <returns>Names of installed skills.</returns>
		public static IReadOnlyList<string> Install(string packageDirectory, string projectDirectory)
		{
			if (packageDirectory == null) throw new ArgumentNullException(nameof(packageDirectory));
			if (projectDirectory == null) throw new ArgumentNullException(nameof(projectDirectory));

			var skillDirectories = Directory.GetDirectories(Path.Combine(packageDirectory, SKILLS_DIRECTORY_NAME))
				.Where(directory => File.Exists(Path.Combine(directory, "SKILL.md")))
				.OrderBy(directory => directory, StringComparer.Ordinal)
				.ToArray();

			foreach (var agentDirectory in AgentSkillDirectories)
			{
				foreach (var skillDirectory in skillDirectories)
				{
					var targetDirectory = Path.Combine(projectDirectory, agentDirectory, Path.GetFileName(skillDirectory));
					if (Directory.Exists(targetDirectory))
					{
						Directory.Delete(targetDirectory, recursive: true);
					}
					CopyDirectory(skillDirectory, targetDirectory);
				}
			}

			return Array.ConvertAll(skillDirectories, Path.GetFileName);
		}

		private static void CopyDirectory(string sourceDirectory, string targetDirectory)
		{
			Directory.CreateDirectory(targetDirectory);
			foreach (var file in Directory.GetFiles(sourceDirectory))
			{
				if (!file.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
				{
					File.WriteAllBytes(Path.Combine(targetDirectory, Path.GetFileName(file)), File.ReadAllBytes(file));
				}
			}
			foreach (var directory in Directory.GetDirectories(sourceDirectory))
			{
				CopyDirectory(directory, Path.Combine(targetDirectory, Path.GetFileName(directory)));
			}
		}
	}
}

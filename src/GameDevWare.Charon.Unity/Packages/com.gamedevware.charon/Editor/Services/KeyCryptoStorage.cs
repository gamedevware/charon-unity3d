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
using System.IO;
using System.Text;
using GameDevWare.Charon.Editor.Utils;
using UnityEditor;
using UnityEngine;

namespace GameDevWare.Charon.Editor.Services
{
	public class KeyCryptoStorage
	{
		private readonly ILogger logger;
		private const string MASTER_KEY_PROPERTY_NAME = "GameDevWare.Charon.APIKeyStorageMasterKey";
		private const string LEGACY_MASTER_KEY_PROPERTY_NAME = "APIKeyStorageIV"; // Triple DES key used by versions 2026.3.4 and older

		private readonly string baseDirectory;
		private byte[] masterKey;

		public KeyCryptoStorage(ILogger logger)
		{
			this.logger = logger;
			this.baseDirectory = Path.Combine(CharonFileUtils.LibraryCharonPath, "Keys");
		}

		public void Initialize()
		{
			this.masterKey = this.InitializeMasterKey();
		}

		public string GetKey(Uri host)
		{
			if (host == null) throw new ArgumentNullException(nameof(host));

			try
			{
				var keyFileName = Path.Combine(this.baseDirectory, this.GetFileNameFor(host));
				if (!File.Exists(keyFileName))
				{
					return null;
				}

				var encryptedKey = File.ReadAllBytes(keyFileName);
				if (ApiKeyCipher.IsEncrypted(encryptedKey))
				{
					return ApiKeyCipher.Decrypt(encryptedKey, this.GetMasterKey());
				}

				var key = ApiKeyCipher.DecryptLegacy(encryptedKey, GetLegacyMasterKey());
				this.StoreKey(host, key); // re-encrypt with current algorithm
				return key;
			}
			catch (Exception error)
			{

				this.logger.Log(LogType.Warning, $"Failed to decrypt API Key for '{host}' host.");
				this.logger.Log(LogType.Warning, error);

				return null;
			}
		}
		public void StoreKey(Uri host, string key)
		{
			if (host == null) throw new ArgumentNullException(nameof(host));
			if (key == null) throw new ArgumentNullException(nameof(key));

			try
			{
				var keyFileName = Path.Combine(this.baseDirectory, this.GetFileNameFor(host));

				if (!Directory.Exists(this.baseDirectory))
				{
					Directory.CreateDirectory(this.baseDirectory);
				}

				File.WriteAllBytes(keyFileName, ApiKeyCipher.Encrypt(key, this.GetMasterKey()));

				this.logger.Log(LogType.Assert, $"Successfully stored API Key for '{host}' host into file.");
			}
			catch (Exception error)
			{
				this.logger.Log(LogType.Warning, $"Failed to encrypt API Key for '{host}' host and save into file.");
				this.logger.Log(LogType.Warning, error);
			}
		}
		public void DeleteKey(Uri host)
		{
			if (host == null) throw new ArgumentNullException(nameof(host));

			try
			{
				var keyFileName = Path.Combine(this.baseDirectory, this.GetFileNameFor(host));
				if (File.Exists(keyFileName))
				{
					File.Delete(keyFileName);
				}
			}
			catch (Exception error)
			{
				this.logger.Log(LogType.Warning, $"Failed to delete API Key for '{host}' host.");
				this.logger.Log(LogType.Warning, error);
			}
		}

		private string GetFileNameFor(Uri host)
		{
			var hostAndPort = new StringBuilder(host.GetComponents(UriComponents.HostAndPort | UriComponents.Path, UriFormat.SafeUnescaped));
			for (var i = 0; i < hostAndPort.Length; i++)
			{
				hostAndPort[i] = char.ToLowerInvariant(hostAndPort[i]);
				if (char.IsLetterOrDigit(hostAndPort[i]))
				{
					continue;
				}
				hostAndPort[i] = '_';
			}
			return hostAndPort.ToString();
		}
		private byte[] GetMasterKey()
		{
			return this.masterKey ?? throw new InvalidOperationException("API key storage is not initialized yet.");
		}
		private static byte[] GetLegacyMasterKey()
		{
			var base64Key = EditorPrefs.GetString(LEGACY_MASTER_KEY_PROPERTY_NAME, string.Empty);
			if (string.IsNullOrEmpty(base64Key))
			{
				throw new InvalidOperationException("Master key for API keys stored by previous versions is missing.");
			}
			return Convert.FromBase64String(base64Key);
		}
		private byte[] InitializeMasterKey()
		{
			try
			{
				var savedKey = Convert.FromBase64String(EditorPrefs.GetString(MASTER_KEY_PROPERTY_NAME, string.Empty));
				if (savedKey.Length == ApiKeyCipher.MASTER_KEY_SIZE)
				{
					return savedKey;
				}
			}
			catch (Exception error)
			{
				this.logger.Log(LogType.Warning, "Master key from EditorPrefs initialization failed. Probably all stored API Keys will be lost.");
				this.logger.Log(LogType.Warning, error);
			}

			this.logger.Log(LogType.Assert, "A new Master key for API keys is created.");

			EditorApplication.update += this.SaveMasterKey;

			return ApiKeyCipher.CreateMasterKey();
		}
		private void SaveMasterKey()
		{
			EditorApplication.update -= this.SaveMasterKey;

			try
			{
				var base64NewKey = Convert.ToBase64String(this.masterKey);
				EditorPrefs.SetString(MASTER_KEY_PROPERTY_NAME, base64NewKey);

				this.logger.Log(LogType.Assert, "Master key for API keys saved to EditorPrefs.");
			}
			catch (Exception error)
			{
				this.logger.Log(LogType.Warning, "Master key save to EditorPrefs failed. Probably all stored API Keys will be lost.");
				this.logger.Log(LogType.Warning, error);
			}
		}
	}
}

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
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace GameDevWare.Charon.Editor.Services
{
	/// <summary>
	/// Encrypts API keys with AES-256-CBC and authenticates them with HMAC-SHA256.
	/// Layout: header (4 bytes), initialization vector (16 bytes), cipher text, HMAC of all previous bytes (32 bytes).
	/// </summary>
	internal static class ApiKeyCipher
	{
		public const int MASTER_KEY_SIZE = ENCRYPTION_KEY_SIZE + AUTHENTICATION_KEY_SIZE;

		private const int ENCRYPTION_KEY_SIZE = 32;
		private const int AUTHENTICATION_KEY_SIZE = 32;
		private const int IV_SIZE = 16;
		private const int BLOCK_SIZE = 16;
		private const int HMAC_SIZE = 32;

		private static readonly byte[] Header = { (byte)'C', (byte)'H', (byte)'K', 2 };

		public static byte[] CreateMasterKey()
		{
			var masterKey = new byte[MASTER_KEY_SIZE];
			using var random = RandomNumberGenerator.Create();
			random.GetBytes(masterKey);
			return masterKey;
		}

		/// <summary>
		/// Checks for the header and size of data produced by <see cref="Encrypt"/>. Data from previous versions has no header.
		/// </summary>
		public static bool IsEncrypted(byte[] data)
		{
			if (data == null) throw new ArgumentNullException(nameof(data));

			return data.Length >= Header.Length + IV_SIZE + BLOCK_SIZE + HMAC_SIZE && data.Take(Header.Length).SequenceEqual(Header);
		}

		public static byte[] Encrypt(string value, byte[] masterKey)
		{
			if (value == null) throw new ArgumentNullException(nameof(value));

			using var aes = CreateAes(masterKey);
			aes.GenerateIV();

			using var encryptor = aes.CreateEncryptor();
			var valueBytes = Encoding.UTF8.GetBytes(value);
			var cipherText = encryptor.TransformFinalBlock(valueBytes, 0, valueBytes.Length);
			var content = Header.Concat(aes.IV).Concat(cipherText).ToArray();

			using var hmac = CreateHmac(masterKey);
			return content.Concat(hmac.ComputeHash(content)).ToArray();
		}
		public static string Decrypt(byte[] data, byte[] masterKey)
		{
			if (!IsEncrypted(data)) throw new CryptographicException("Encrypted data has an unknown format.");

			var contentLength = data.Length - HMAC_SIZE;
			using var hmac = CreateHmac(masterKey);
			if (!CryptographicOperations.FixedTimeEquals(hmac.ComputeHash(data, 0, contentLength), data.AsSpan(contentLength)))
			{
				throw new CryptographicException("Encrypted data is damaged or was encrypted with a different key.");
			}

			using var aes = CreateAes(masterKey);
			aes.IV = data.Skip(Header.Length).Take(IV_SIZE).ToArray();

			using var decryptor = aes.CreateDecryptor();
			var cipherTextOffset = Header.Length + IV_SIZE;
			return Encoding.UTF8.GetString(decryptor.TransformFinalBlock(data, cipherTextOffset, contentLength - cipherTextOffset));
		}

		/// <summary>
		/// Decrypts data stored by versions 2026.3.4 and older. They used Triple DES in ECB mode.
		/// </summary>
		public static string DecryptLegacy(byte[] data, byte[] legacyMasterKey)
		{
			if (data == null) throw new ArgumentNullException(nameof(data));
			if (legacyMasterKey == null) throw new ArgumentNullException(nameof(legacyMasterKey));

			using var tripleDes = TripleDES.Create();
			tripleDes.Key = legacyMasterKey;
			tripleDes.Mode = CipherMode.ECB;
			tripleDes.Padding = PaddingMode.PKCS7;

			using var decryptor = tripleDes.CreateDecryptor();
			using var textStream = new StreamReader(new MemoryStream(decryptor.TransformFinalBlock(data, 0, data.Length)), Encoding.UTF8);
			return textStream.ReadToEnd().Trim('\0');
		}

		private static Aes CreateAes(byte[] masterKey)
		{
			ValidateMasterKey(masterKey);

			var aes = Aes.Create();
			aes.Key = masterKey.Take(ENCRYPTION_KEY_SIZE).ToArray();
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			return aes;
		}
		private static HMACSHA256 CreateHmac(byte[] masterKey)
		{
			ValidateMasterKey(masterKey);

			return new HMACSHA256(masterKey.Skip(ENCRYPTION_KEY_SIZE).ToArray());
		}
		private static void ValidateMasterKey(byte[] masterKey)
		{
			if (masterKey == null) throw new ArgumentNullException(nameof(masterKey));
			if (masterKey.Length != MASTER_KEY_SIZE) throw new ArgumentException($"Master key should be {MASTER_KEY_SIZE} bytes long.", nameof(masterKey));
		}
	}
}

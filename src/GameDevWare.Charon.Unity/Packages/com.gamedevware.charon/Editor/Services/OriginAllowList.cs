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
using System.Collections.Concurrent;

namespace GameDevWare.Charon.Editor.Services
{
	/// <summary>
	/// List of web origins (scheme, host and port) which are allowed to access <see cref="UnityResourceServer"/>.
	/// </summary>
	internal sealed class OriginAllowList
	{
		private const char SEPARATOR = '\n';

		private readonly ConcurrentDictionary<string, bool> origins = new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

		public void Add(Uri address)
		{
			if (address == null) throw new ArgumentNullException(nameof(address));
			if (!address.IsAbsoluteUri || (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps))
				throw new ArgumentException($"Address '{address}' should be an absolute HTTP(S) URL.", nameof(address));

			this.origins[address.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)] = true;
		}

		/// <summary>
		/// Check value of "Origin" header. Missing, empty and "null" origins are not allowed.
		/// </summary>
		public bool IsAllowed(string origin)
		{
			return !string.IsNullOrEmpty(origin) && this.origins.ContainsKey(origin);
		}

		public void Load(string savedOrigins)
		{
			foreach (var origin in (savedOrigins ?? string.Empty).Split(new[] { SEPARATOR }, StringSplitOptions.RemoveEmptyEntries))
			{
				this.origins[origin] = true;
			}
		}
		public string Save()
		{
			return string.Join(SEPARATOR.ToString(), this.origins.Keys);
		}
	}
}

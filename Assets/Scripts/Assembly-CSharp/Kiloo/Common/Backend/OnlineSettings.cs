using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend
{
	public sealed class OnlineSettings<T>
	{
		private class Data
		{
			public T data;

			public DateTime expires;

			public byte[] hash;
		}

		private const string API_GET_SETTINGS = "api/v2/settings";

		private const string ONLINESETTINGS_EXPIRES = "onlinesettings_expires";

		private const string ONLINESETTINGS_HASH = "onlinesettings_hash";

		[NotNull]
		private Data _data;

		private readonly Uri _baseUri;

		private readonly string _file;

		private readonly IJsonSerializer _jsonSerializer;

		private readonly IDictionary<string, string> _parameters;

		[CompilerGenerated]
		private Action m_downloaded;

		public bool isDownloading { get; private set; }

		[NotNull]
		public T data => default;

		public IDictionary<string, string> parameters => null;

		public event Action downloaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public OnlineSettings([NotNull] Uri baseUri, [CanBeNull] string file, [NotNull] IJsonSerializer jsonSerializer)
		{
		}

		public Coroutine DownloadIfExpired()
		{
			return null;
		}

		public Coroutine Download()
		{
			return null;
		}

		private Data Load()
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}

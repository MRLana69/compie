using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	public class ExternalAssetRequest<T> : AssetRequest where T : UnityEngine.Object
	{
		private HttpClient _httpClient;

		private CancellationTokenSource _cancellationToken;

		private Task<HttpResponseMessage> _task;

		private Task<Stream> _cacheTask;

		private FileStorage _tempStorage;

		private byte[] _cachedData;

		private string _url;

		public ExternalAssetRequest(string assetId, string url, SemaphoreSlim semaphore, Log logger, AssetManagerSettings settings, HttpClient httpClient, FileStorage tempStorage, AssetCompletionQueue queue)
			: base(null, null, null, null, null)
		{
		}

		public override Type GetAssetType()
		{
			return null;
		}

		protected override Task WaitForCompletion()
		{
			return null;
		}

		protected override Task<UnityEngine.Object> GetResult()
		{
			return null;
		}

		private Texture2D GetTextureFromBytes(byte[] bytes)
		{
			return null;
		}

		protected override void OnUnload()
		{
		}

		public override float GetProgress()
		{
			return 0f;
		}

		protected override bool CanBeUnloaded()
		{
			return false;
		}

		protected override string GetIdentifier()
		{
			return null;
		}
	}
}

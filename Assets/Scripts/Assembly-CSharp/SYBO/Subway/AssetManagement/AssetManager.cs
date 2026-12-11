using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;
using SYBO.Core.Storage;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	public class AssetManager
	{
		private static AssetManager _instance;

		private const int CacheExpiration = 604800;

		private Dictionary<Type, SemaphoreSlim> _semaphores;

		private SemaphoreSlim _defaultSemaphore;

		private Log _logger;

		private AssetCompletionQueue _queue;

		private AssetManagerSettings _settings;

		private HttpClient _httpClient;

		private SpriteAtlasRequestResolver _spriteAtlasRequestResolver;

		private FileStorage _tempStorage;

		public Dictionary<string, AssetRequest> AssetRequests;

		public static AssetManager Instance => null;

		private AssetManager()
		{
		}

		public void PreInitialize()
		{
		}

		public Task Initialize(HttpClient httpClient)
		{
			return null;
		}

		public void LoadSpriteAtlas(string key)
		{
		}

		private SemaphoreSlim GetSemaphore<T>()
		{
			return null;
		}

		private SemaphoreSlim GetSemaphore(Type type)
		{
			return null;
		}

		public void ClearCache()
		{
		}

		public AssetRequest GetExternalRequest<T>(string assetId, string url) where T : UnityEngine.Object
		{
			return null;
		}

		public AssetRequest GetRequest<T>(string assetId) where T : UnityEngine.Object
		{
			return null;
		}

		public void ReleaseRequest(AuthProvider provider, MetaPlayer metaPlayer, IAssetClient client)
		{
		}

		public void ReleaseRequest(string assetId, IAssetClient client)
		{
		}

		public void Update()
		{
		}
	}
}

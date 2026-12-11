using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.AssetManagement.Analytics;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	public abstract class AssetRequest
	{
		private List<IAssetClient> _registeredClients;

		private List<IAssetClient> _delayedCompletionNotifications;

		private AssetCompletionQueue _queue;

		private Stopwatch _stopWatch;

		public RequestStatus Status;

		protected Log _logger;

		private SemaphoreSlim _semaphore;

		private AssetManagerSettings _settings;

		private Task _loadingTask;

		private AssetLoadCompletionDataEvent _analyticsEvent;

		protected UnityEngine.Object Asset { get; set; }

		public string AssetId { get; private set; }

		public List<IAssetClient> GetRegisteredClients()
		{
			return null;
		}

		public abstract Type GetAssetType();

		protected AssetRequest(string assetId, Log logger, SemaphoreSlim semaphore, AssetManagerSettings settings, AssetCompletionQueue queue)
		{
		}

		public T GetAsset<T>() where T : UnityEngine.Object
		{
			return null;
		}

		private void AddClient(IAssetClient client)
		{
		}

		private bool HasClients()
		{
			return false;
		}

		internal void RemoveClient(IAssetClient client)
		{
		}

		public void Load(IAssetClient client)
		{
		}

		private void NotifyLater(IAssetClient client)
		{
		}

		public void NotifyDelayedCompletions()
		{
		}

		private void LoadAsync()
		{
		}

		private void OnResolved(UnityEngine.Object result)
		{
		}

		public void NotifyCallers()
		{
		}

		private void OnFailed()
		{
		}

		private void SetStatus(RequestStatus status)
		{
		}

		private void OnSuccess(UnityEngine.Object asset)
		{
		}

		private void TryToTrackCompletion(bool result)
		{
		}

		public long GetElapsedTime()
		{
			return 0L;
		}

		protected virtual bool CanBeUnloaded()
		{
			return false;
		}

		public void TryToUnload()
		{
		}

		protected abstract void OnUnload();

		public abstract float GetProgress();

		protected abstract Task WaitForCompletion();

		protected abstract Task<UnityEngine.Object> GetResult();

		protected abstract string GetIdentifier();
	}
}

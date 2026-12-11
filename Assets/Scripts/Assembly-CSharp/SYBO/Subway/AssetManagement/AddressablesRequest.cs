using System;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SYBO.Subway.AssetManagement
{
	public class AddressablesRequest<T> : AssetRequest where T : UnityEngine.Object
	{
		private AsyncOperationHandle<T> _loadAssetTask;

		public AddressablesRequest(string assetId, SemaphoreSlim semaphore, Log logger, AssetManagerSettings settings, AssetCompletionQueue queue)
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

		protected override void OnUnload()
		{
		}

		public override float GetProgress()
		{
			return 0f;
		}

		protected override string GetIdentifier()
		{
			return null;
		}
	}
}

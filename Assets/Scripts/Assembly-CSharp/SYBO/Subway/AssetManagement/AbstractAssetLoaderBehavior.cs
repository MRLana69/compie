using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	public abstract class AbstractAssetLoaderBehavior<T> : CacheBehavior where T : Object
	{
		private AbstractAssetLoader<T> _loader;

		public bool HasRequest => false;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Request(string assetId)
		{
		}

		public void RequestExternal(string id, string url)
		{
		}

		private void CreateLoader()
		{
		}

		public void RegisterAssetFallback(string source, string target)
		{
		}

		public bool IsFallback()
		{
			return false;
		}

		protected abstract void OnRequestStarted();

		protected abstract void OnRequestStopped();

		protected abstract void OnRequestSuccess(T obj);

		protected abstract void OnRequestError();

		protected abstract void OnAwake();

		protected abstract void OnInnerEnabled();

		protected abstract void OnInnerDisabled();

		private void OnDestroy()
		{
		}

		public void Clean()
		{
		}

		public void CleanFallbacks()
		{
		}
	}
}

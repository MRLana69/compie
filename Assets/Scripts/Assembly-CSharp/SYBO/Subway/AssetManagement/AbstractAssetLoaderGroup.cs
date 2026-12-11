using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	public class AbstractAssetLoaderGroup : IAssetClient
	{
		[CompilerGenerated]
		private Action m_OnRequestsStarted;

		[CompilerGenerated]
		private Action m_OnRequestsStopped;

		[CompilerGenerated]
		private Action m_OnRequestsSuccess;

		[CompilerGenerated]
		private Action<AssetRequest> m_OnRequestSingleSuccess;

		[CompilerGenerated]
		private Action<AssetRequest> m_OnRequestSingleError;

		[CompilerGenerated]
		private Action m_OnRequestsError;

		private List<AssetRequest> _requests;

		private Dictionary<string, AssetRequest> _assetFallbacks;

		private bool _notified;

		public string Identifier { get; set; }

		public object Owner { get; set; }

		public event Action OnRequestsStarted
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

		public event Action OnRequestsStopped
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

		public event Action OnRequestsSuccess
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

		public event Action<AssetRequest> OnRequestSingleSuccess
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

		public event Action<AssetRequest> OnRequestSingleError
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

		public event Action OnRequestsError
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

		public AbstractAssetLoaderGroup()
		{
		}

		public AbstractAssetLoaderGroup(object owner)
		{
		}

		public void ClearFallbacks()
		{
		}

		public T GetAsset<T>(string id) where T : UnityEngine.Object
		{
			return null;
		}

		public T[] GetRawAssets<T>() where T : UnityEngine.Object
		{
			return null;
		}

		public void Register<T>(string id) where T : UnityEngine.Object
		{
		}

		public void RegisterFallback<T>(string id, string fallbackId) where T : UnityEngine.Object
		{
		}

		public void Load()
		{
		}

		public void Release<T>(string id) where T : UnityEngine.Object
		{
		}

		public void ReleaseAll()
		{
		}

		public void OnAssetLoadSuccess(AssetRequest request)
		{
		}

		public void OnAssetLoadError(AssetRequest request)
		{
		}

		private void Notify()
		{
		}

		private bool IsComplete()
		{
			return false;
		}

		public string GetFirstFailed()
		{
			return null;
		}

		private bool HasAnyFailed()
		{
			return false;
		}

		public bool IsFullyLoaded()
		{
			return false;
		}
	}
}

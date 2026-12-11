using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	public class AbstractAssetLoader<T> : IAssetClient where T : UnityEngine.Object
	{
		private string _assetId;

		private string _url;

		private bool _isReady;

		private AssetRequest _request;

		[CompilerGenerated]
		private Action m_OnRequestStarted;

		[CompilerGenerated]
		private Action m_OnRequestStopped;

		[CompilerGenerated]
		private Action<T> m_OnRequestSuccess;

		[CompilerGenerated]
		private Action m_OnRequestError;

		private Dictionary<string, string> _assetFallbacks;

		public bool HasRequest => false;

		public string Identifier { get; set; }

		public object Owner { get; set; }

		public event Action OnRequestStarted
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

		public event Action OnRequestStopped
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

		public event Action<T> OnRequestSuccess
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

		public event Action OnRequestError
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

		public AbstractAssetLoader()
		{
		}

		public AbstractAssetLoader(object owner)
		{
		}

		public AbstractAssetLoader(object owner, bool ready)
		{
		}

		public void SetAsReady(bool value)
		{
		}

		public void Request(string assetId)
		{
		}

		public void RequestExternal(string id, string url)
		{
		}

		public void TryStartRequest()
		{
		}

		public void ClearRequest()
		{
		}

		public void ClearFallbacks()
		{
		}

		public void OnAssetLoadSuccess(AssetRequest request)
		{
		}

		public void OnAssetLoadError(AssetRequest request)
		{
		}

		public void RegisterAssetFallback(string source, string target)
		{
		}

		public bool IsFallback()
		{
			return false;
		}

		public bool IsLoading()
		{
			return false;
		}

		public bool IsLoading(string id)
		{
			return false;
		}

		public float GetProgress()
		{
			return 0f;
		}
	}
}

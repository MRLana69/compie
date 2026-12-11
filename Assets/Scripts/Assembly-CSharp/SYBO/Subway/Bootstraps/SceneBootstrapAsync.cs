using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	public class SceneBootstrapAsync : MonoBehaviour
	{
		[CompilerGenerated]
		private Action<BootstrapItemAsync, float, float> m_ItemStartRefresh;

		[CompilerGenerated]
		private Action<BootstrapItemAsync, float> m_ItemComplete;

		[CompilerGenerated]
		private Action m_BootstrapComplete;

		[SerializeField]
		private List<BootstrapItemAsync> _bootstrapItems;

		private bool _isRefreshing;

		private BootstrapItemStateInfoAsync loadingSliceCtx;

		private Log _logger;

		public event Action<BootstrapItemAsync, float, float> ItemStartRefresh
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

		public event Action<BootstrapItemAsync, float> ItemComplete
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

		public event Action BootstrapComplete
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

		protected virtual void Start()
		{
		}

		private void OnFirstBootStrapComplete()
		{
		}

		private Task Refresh()
		{
			return null;
		}

		public T GetBootstrapItem<T>() where T : BootstrapItemAsync
		{
			return null;
		}
	}
}

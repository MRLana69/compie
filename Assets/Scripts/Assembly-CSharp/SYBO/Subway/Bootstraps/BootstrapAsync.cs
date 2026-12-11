using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	public class BootstrapAsync : SingletonMonoBehaviourAsync<BootstrapAsync>
	{
		public const string MainSceneName = "Main";

		[CompilerGenerated]
		private Action<BootstrapItemAsync, float> m_ItemComplete;

		[CompilerGenerated]
		private Action<BootstrapItemAsync, float, float> m_ItemStartRefresh;

		[CompilerGenerated]
		private Action m_BootstrapComplete;

		[SerializeField]
		private List<BootstrapItemAsync> _bootstrapItems;

		private bool _isInitialized;

		private bool _isRefreshing;

		private CancellationTokenSource _cancellationToken;

		private Task _sceneLoadingTask;

		private Log _logger;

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

		private void Start()
		{
		}

		private void OnAppQuit()
		{
		}

		private Task Initialize()
		{
			return null;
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

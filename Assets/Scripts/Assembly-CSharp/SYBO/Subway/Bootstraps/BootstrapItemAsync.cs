using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[Serializable]
	public class BootstrapItemAsync : ScriptableObject
	{
		public static Action<string> OnStartRefresh;

		public static Action<string> OnEndRefresh;

		[SerializeField]
		private bool _isEnabled;

		protected bool _isInitialized;

		[CompilerGenerated]
		private Action<float> m_OnItemLoading;

		protected Log _logger;

		public bool IsEnabled => false;

		public virtual float ProgressWeight => 0f;

		public event Action<float> OnItemLoading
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

		protected virtual void OnEnable()
		{
		}

		public virtual void Initialize(Log logger)
		{
		}

		public Task Refresh()
		{
			return null;
		}

		protected virtual Task RefreshImplementation()
		{
			return null;
		}

		public virtual T GetAs<T>() where T : BootstrapItemAsync
		{
			return null;
		}

		protected void OnLoadStepComplete(float progress)
		{
		}
	}
}

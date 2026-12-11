using System;
using System.Collections.Generic;

namespace SYBO.Components.UI
{
	public class NavigationContext
	{
		private ViewConfig _viewConfig;

		private string _viewConfigId;

		private bool _applyDefaults;

		private Dictionary<Type, StateInfo> _storage;

		public ViewConfig ViewConfig
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool RemoveCurrentFromStack { get; set; }

		public bool ShouldApplyDefaults => false;

		public string ViewConfigId => null;

		public string ViewName => null;

		public NavigationContext(ViewConfig viewConfig)
		{
		}

		public NavigationContext(string viewConfigId)
		{
		}

		public void ApplyDefaults()
		{
		}

		public void ApplyDefaultContextsFrom(ViewConfig config)
		{
		}

		public T Get<T>() where T : StateInfo
		{
			return null;
		}

		public void Set<T>(T value) where T : StateInfo
		{
		}

		public void Set(StateInfo value)
		{
		}

		public bool TryGet<T>(out T data) where T : StateInfo
		{
			data = null;
			return false;
		}

		public static NavigationContext Build(string viewConfigId, StateInfo stateInfo = null)
		{
			return null;
		}

		public static NavigationContext Build(ViewConfig viewConfig, StateInfo stateInfo = null)
		{
			return null;
		}

		protected static void InitInternal(NavigationContext navigationContext, StateInfo stateInfo)
		{
		}
	}
}

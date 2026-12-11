using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace AppRefresh
{
	public static class AppRefreshHandler
	{
		[CompilerGenerated]
		private static Action<RefreshType> m_willRefresh;

		[CompilerGenerated]
		private static Action<RefreshType> m_refresh;

		[CompilerGenerated]
		private static Action<RefreshType> m_hasRefreshed;

		public static bool refreshInProgress { get; private set; }

		public static bool pendingAppRefresh { get; private set; }

		public static event Action<RefreshType> willRefresh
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

		public static event Action<RefreshType> refresh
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

		public static event Action<RefreshType> hasRefreshed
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

		public static bool HasFlag(this RefreshType obj, RefreshType flag)
		{
			return false;
		}

		public static Coroutine StartRefresh(RefreshType restartType, Action callback = null)
		{
			return null;
		}

		private static IEnumerator PerformRefresh(RefreshType restartType, Action callback = null)
		{
			return null;
		}

		private static void InvokeIfFlagged(Action<RefreshType> action, RefreshType requestedType, RefreshType flag)
		{
		}

		public static void QueueAppRefresh()
		{
		}

		private static void Log(string msg)
		{
		}
	}
}

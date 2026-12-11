using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Utility
{
	public class ApplicationState : MonoBehaviour
	{
		private static ApplicationState _instance;

		private static bool _isQuitting;

		private Action _resumed;

		private Action _paused;

		private Action _focused;

		private Action _unfocused;

		private Action _quit;

		private bool _isPaused;

		private bool _hasFocus;

		public static bool isPaused => false;

		public static bool hasFocus => false;

		public static bool isQuitting => false;

		public static event Action paused
		{
			add
			{
			}
			remove
			{
			}
		}

		public static event Action resumed
		{
			add
			{
			}
			remove
			{
			}
		}

		public static event Action focused
		{
			add
			{
			}
			remove
			{
			}
		}

		public static event Action unfocused
		{
			add
			{
			}
			remove
			{
			}
		}

		public static event Action quit
		{
			add
			{
			}
			remove
			{
			}
		}

		private static ApplicationState GetInstance()
		{
			return null;
		}

		[UsedImplicitly]
		private void OnApplicationPause(bool paused)
		{
		}

		[UsedImplicitly]
		private void OnApplicationFocus(bool inFocus)
		{
		}

		[UsedImplicitly]
		private void OnApplicationQuit()
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}

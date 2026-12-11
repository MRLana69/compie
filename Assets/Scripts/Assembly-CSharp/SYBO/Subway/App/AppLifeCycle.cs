using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.App
{
	public class AppLifeCycle : MonoBehaviour
	{
		[CompilerGenerated]
		private Action m_OnApplicationQuitEvent;

		[CompilerGenerated]
		private Action<bool> m_OnApplicationFocusEvent;

		[CompilerGenerated]
		private Action<bool> m_OnApplicationPauseEvent;

		public event Action OnApplicationQuitEvent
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

		public event Action<bool> OnApplicationFocusEvent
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

		public event Action<bool> OnApplicationPauseEvent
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

		public void Awake()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnApplicationFocus(bool focus)
		{
		}

		private void OnApplicationPause(bool pause)
		{
		}
	}
}

using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI
{
	public class CountdownPopupManager
	{
		private static CountdownPopupManager _instance;

		private const int DEFAULT_COUNTDOWN = 3;

		private bool _skippedFirstFrame;

		private Coroutine _countdownCoroutine;

		private Action _customEndLogic;

		[CompilerGenerated]
		private Action m_onCountdownEnded;

		public static CountdownPopupManager instance => null;

		public float countdownInSeconds { get; private set; }

		public bool isCountdownActive { get; private set; }

		public event Action onCountdownEnded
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

		public void StartCountdown(float countdown = 3f, Action customEndLogic = null)
		{
		}

		public void StopCountdown()
		{
		}

		private void CountdownEnded()
		{
		}

		private void DefaultEndLogic()
		{
		}

		private IEnumerator Update()
		{
			return null;
		}
	}
}

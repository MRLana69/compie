using System;
using System.Runtime.CompilerServices;
using Kiloo.Common.Timer;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Generic
{
	public class TimerHelper : MonoBehaviour
	{
		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UISprite _animatedClock;

		[SerializeField]
		private UISprite _clockFrame;

		[SerializeField]
		private UILabel _timerTime;

		[SerializeField]
		private HorizontalLayout _timerLayout;

		[SerializeField]
		private TimeSpinner _timerSpinner;

		private DateTime _endTime;

		private int _lastTimerLength;

		private Timer _refreshTimer;

		private bool _timerIsRunning;

		private string _timerText;

		[CompilerGenerated]
		private Action m_onTimerEnded;

		public event Action onTimerEnded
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

		public void StartTimer(TimeSpan timeSpan)
		{
		}

		public void StartTimer(DateTime endTime)
		{
		}

		public void StopTimer()
		{
		}

		public void SetAlignment(HorizontalAlignment alignment)
		{
		}

		public void SetTimerColors(Color contentColor, Color backgroundColor)
		{
		}

		public void SetTimerText(string text)
		{
		}

		public void HideIcon()
		{
		}

		public void ShowIcon()
		{
		}

		private void StartInternalTimer()
		{
		}

		private void StopInternalTimer()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void TimerRefreshed()
		{
		}

		private void RefreshTimerLabels(TimeSpan expireTime)
		{
		}

		private void AlignBackground()
		{
		}

		private void AnimateClock(bool animate, bool timeExpired = false)
		{
		}
	}
}

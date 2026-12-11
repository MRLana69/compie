using System;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class AlignTimer : MonoBehaviour
	{
		[SerializeField]
		private Layout _timeLayout;

		[SerializeField]
		private UILabel _timeLabel;

		[SerializeField]
		private UISprite _animatedClock;

		[SerializeField]
		private UISprite _clockFrame;

		private int _savedTime;

		private bool _shouldAlignTime;

		public void SetTimerColor(Color color)
		{
		}

		public void SetTimeRemaining(TimeSpan ts)
		{
		}
	}
}

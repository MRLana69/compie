using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Components.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class CoinMeterProgressBar : MonoBehaviour
	{
		[SerializeField]
		public ProgressBar ProgressBar;

		[SerializeField]
		public RectTransform MainTransform;

		[SerializeField]
		public Image FillImage;

		[SerializeField]
		public Image HighlightImage;

		public Action OnEnterComplete;

		private List<CoinMeterRewardWidget> _rewardWidgets;

		private Vector2 _originalAnchorPos;

		private Coroutine _barAnimation;

		private int _animationSpeed;

		public void Initialize(int speed)
		{
		}

		public void Enter(int direction)
		{
		}

		public void Exit(int direction)
		{
		}

		private void OnDestroy()
		{
		}

		public void Clean()
		{
		}

		private void ClearAnimation()
		{
		}

		private IEnumerator AnimateOut(int direction)
		{
			return null;
		}

		private IEnumerator AnimateIn(int direction)
		{
			return null;
		}

		public void AddReward(CoinMeterRewardWidget widget)
		{
		}

		public CoinMeterRewardWidget GetRewardWidget(int index)
		{
			return null;
		}
	}
}

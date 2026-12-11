using System;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class EventCoinsMiniBar : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _root;

		[SerializeField]
		private float _dropAnimationTs;

		[SerializeField]
		private UITimeUpdater _timeIndicator;

		[SerializeField]
		private Image _timerBackground;

		[SerializeField]
		private Color _expirationWarningColor;

		[SerializeField]
		private bool _showExpirationWarning;

		[SerializeField]
		private long _warningThreshold;

		[SerializeField]
		private CurrencyCounter _currencyCounter;

		[SerializeField]
		private CurrencyCounterState _defaultCurrencyCounterState;

		[SerializeField]
		private CanvasGroup _canvasGroups;

		private Color _originalColor;

		private float _offsetY;

		private float _originalAnchorY;

		private void Awake()
		{
		}

		private void InitAnimationParams()
		{
		}

		public void UpdateVisibility(bool visible)
		{
		}

		private void DropDown(float duration)
		{
		}

		private void DropUp()
		{
		}

		public void Show()
		{
		}

		public void ShowImmediate()
		{
		}

		public void Hide()
		{
		}

		public void Init()
		{
		}

		public void Init(DateTime endTime)
		{
		}

		private void UpdateTimeIndicator(DateTime endTime)
		{
		}
	}
}

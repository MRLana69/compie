using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PromotionMenuButton : MonoBehaviour
	{
		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private TimerColorReceiver _timerColorReceiver;

		[Space]
		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private Image _iconImage;

		[SerializeField]
		private bool _debug;

		[SerializeField]
		private ImageLoader _widgetIconLoader;

		private DateTime _endTime;

		private Sprite _defaultIcon;

		private PurchaseFlowController _purchaseFlowController;

		private UIItemVisualsSystem _itemVisualsSystem;

		private void OnEnable()
		{
		}

		public void SetData(HomeButtonPromotionDisplayData promotionDisplay, ScheduledPromotionData data)
		{
		}

		private void Update()
		{
		}

		private void SetAction(UnityAction onClick)
		{
		}

		private void SetEndTime(DateTime endTime)
		{
		}
	}
}

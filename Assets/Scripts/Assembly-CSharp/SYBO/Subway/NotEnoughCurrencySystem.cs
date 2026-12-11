using SYBO.Common;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class NotEnoughCurrencySystem : ScriptableObjectSystem
	{
		[SerializeField]
		private EventChannel _pauseEvent;

		[SerializeField]
		private EventChannel _unpauseEvent;

		[SerializeField]
		private BoolVariable _isInPlayVariable;

		[SerializeField]
		private BoolVariable _isGamePaused;

		private bool _isPausedByThis;

		private void OnEnable()
		{
		}

		public void ShowWithProduct(CurrencyType currencyType, int amountNeeded, ProductData linkedProduct, UnityAction<bool> callback = null)
		{
		}

		public void Show(CurrencyType currencyType, UnityAction<bool> callback = null)
		{
		}

		public void Show(CurrencyType currencyType, int amountNeeded, UnityAction<bool> callback = null)
		{
		}

		private void Show(CurrencyType currencyType, int amountNeeded, ProductData linkedProduct, UnityAction<bool> callback = null)
		{
		}

		private void NavigateTo(string viewConfigId, NotEnoughCurrencyStateInfo info)
		{
		}

		public void Dismiss(bool unpause = true)
		{
		}
	}
}

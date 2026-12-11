using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class IntValueWidget : MonoBehaviour
	{
		[SerializeField]
		private CurrencyType _currencyType;

		[SerializeField]
		private TextMeshProUGUI _currencyValueText;

		public bool Locked { get; private set; }

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void WalletOnOnCurrencyUpdated(Currency arg1, int arg2, RewardOrigin arg3)
		{
		}

		public void UpdateText()
		{
		}

		public void LockText()
		{
		}

		public void UnlockText()
		{
		}
	}
}

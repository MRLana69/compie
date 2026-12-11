using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class EndRunCoinDoubler : MonoBehaviour
	{
		[SerializeField]
		private GameObject _purchaseCoinDoublerGroup;

		[SerializeField]
		private PriceDisplay _buyDoubleCoinsPriceDisplay;

		[SerializeField]
		private GameObject _activeVisuals;

		[SerializeField]
		private GameObject _loadingVisuals;

		[SerializeField]
		private GameObject _coinDoublerOwnedGroup;

		private ProductData _doubleCoinsProduct;

		private PurchaseFlowController _purchaseFlowController;

		public void Initialize(bool ownsCoinDoubler)
		{
		}

		public void DoubleCoinsButton_Clicked()
		{
		}

		private void HandleOnDoubleCoinsPurchaseSucceeded()
		{
		}

		private void HandleOnDoubleCoinsPurchaseFailed()
		{
		}
	}
}

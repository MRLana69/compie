using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class PurchaseDisplay : MonoBehaviour
	{
		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private GameObject _viewLabelRoot;

		[SerializeField]
		private GameObject _costRoot;

		[SerializeField]
		private GameObject _ownedGroup;

		public void Refresh(PurchaseDisplayState purchaseDisplayState, Currency cost, bool isOwned = false)
		{
		}
	}
}

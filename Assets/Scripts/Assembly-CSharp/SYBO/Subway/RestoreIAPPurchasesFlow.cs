using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class RestoreIAPPurchasesFlow : MonoBehaviour
	{
		private const string RestoredCoinDoublerKey = "ui.store.restoredCoinDoubler";

		private const string RestoredCharactersKey = "ui.store.restoredCharacters";

		private const string RestoredBoardsKey = "ui.store.restoredHoverboards";

		public void RestorePurchases()
		{
		}

		private void OnEnable()
		{
		}

		private void HandleOnDoneRestoringPurchases(RestoreProductsEventData eventData)
		{
		}

		private void OnDisable()
		{
		}
	}
}

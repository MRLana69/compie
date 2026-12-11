using UI.Screens;
using UnityEngine;

namespace UI.Helpers
{
	public class FirstPurchaseBonusQuickShopHelper : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _scrollViewWidget;

		[SerializeField]
		private StoreScreen _storeScreen;

		[SerializeField]
		private Vector2 _firstPurchaseBonusScrollViewWidgetSize;

		private Vector2 _startSize;

		private void Awake()
		{
		}

		private void OnFirstPurchaseBonusBecameInactive()
		{
		}

		private void OnStoreScreenHasAppeared()
		{
		}

		private void SetScrollWidgetSize(Vector2 size)
		{
		}
	}
}

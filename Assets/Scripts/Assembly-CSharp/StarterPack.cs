using System;
using InApp;
using Kiloo.Common.Backend.PurchaseValidation;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

public class StarterPack : MonoBehaviour
{
	[Serializable]
	private class CellElements
	{
		public GameObject _gameObject;

		public UISprite _cellSprite;

		public UILabel _cellLabel;
	}

	[SerializeField]
	private CellElements[] _cells;

	[SerializeField]
	private TableLayout _cellLayout;

	[SerializeField]
	private UILabel _titelLabel;

	[SerializeField]
	private UISprite _mainIcon;

	[SerializeField]
	private FitSpriteToWidget _mainIconFitter;

	[SerializeField]
	private UIButtonOverlayOff _priceButton;

	[SerializeField]
	private UILabel _priceLabel;

	private InAppData.BundleTier _lastPurchasedBundle;

	private InAppItemModel _currentBundleItemModel;

	public void Init()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SetCallbacks()
	{
	}

	private void RemoveCallbacks()
	{
	}

	private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
	{
	}

	private void Setup()
	{
	}

	private Vector3 GetSpriteRotation(InAppItemModel.ItemType type)
	{
		return default;
	}

	private string GetSpriteName(InAppItemModel.ItemType type)
	{
		return null;
	}

	private Vector2 GetCellSize(int index, int amount)
	{
		return default;
	}

	private InAppData.BundleTier GetBundleToSell()
	{
		return InAppData.BundleTier.None;
	}

	private string GetFormattedAmount(int amount)
	{
		return null;
	}

	public void OnBuyClicked()
	{
	}
}

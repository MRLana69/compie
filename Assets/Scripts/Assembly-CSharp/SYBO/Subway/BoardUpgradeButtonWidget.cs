using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoardUpgradeButtonWidget : NonConsumableItemSkinButton
	{
		[SerializeField]
		private Sprite _defaultIcon;

		[SerializeField]
		private ImageLoader _imageLoader;

		[SerializeField]
		private GameObject _upgradeOwnedIndicator;

		[SerializeField]
		private GameObject _upgradeOnIndicator;

		[SerializeField]
		private SYBOButton _button;

		private HoverboardSystem _hoverboardSystem;

		private void Awake()
		{
		}

		private void FetchHoverboardSystem()
		{
		}

		public void SetData(string id, BoardVariationData variationData, Action<NonConsumableItemSkinButton> selectedCallback)
		{
		}

		protected override string GetNotificationPath(string itemId, string skinId)
		{
			return null;
		}

		public void SetClickable(bool clickable)
		{
		}

		public void SetUpgradePurchaseState(bool isOwned)
		{
		}

		public void SetUpgradeOn(bool isOn)
		{
		}

		private void UpdateIcon(BoardVariationData variationData)
		{
		}
	}
}

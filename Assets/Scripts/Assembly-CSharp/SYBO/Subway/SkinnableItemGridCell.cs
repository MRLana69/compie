using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class SkinnableItemGridCell : UIRecycleScrollingElement
	{
		[SerializeField]
		private Image _selectedCellFrame;

		[SerializeField]
		private Animator _cellAnimator;

		[SerializeField]
		private GameObject _ownedIndicator;

		[SerializeField]
		private GameObject _selectedItemIndicator;

		[SerializeField]
		private SYBOButton _cellButton;

		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		[SerializeField]
		private AddedMultiplierWidget _multiplierWidget;

		private ISkinnableItemGrid _itemGrid;

		public BreadcrumbNotificationNode NotificationNode => null;

		public ISkinnableItem Item { get; private set; }

		public string DisplayedSkinId { get; protected set; }

		public abstract IItemSkinIdentifier DisplayedItemIdentifier { get; }

		protected abstract TemporaryMultiplierType MultiplierType { get; }

		protected abstract string GetNotificationPath();

		protected virtual void Awake()
		{
		}

		public virtual void SetData(ISkinnableItem item, ISkinnableItemGrid itemGrid, bool isSelectedItem)
		{
		}

		public override void CleanupElement()
		{
		}

		protected virtual void UpdateVisuals()
		{
		}

		private void OnDisable()
		{
		}

		public virtual void DisableCell()
		{
		}

		protected void SetItemMultiplier()
		{
		}

		public virtual void SetHighlightState(bool selected)
		{
		}

		public virtual void SetSelectedState(bool selected)
		{
		}

		private void RefreshOwnedIndicator()
		{
		}

		private void ShowNotificationIcon()
		{
		}

		private void OnGridCellSelected()
		{
		}

		private void HandleHighlightedItemChanged(IItemSkinIdentifier itemIdentifier)
		{
		}

		protected void HandleSelectedItemChanged(IItemSkinIdentifier itemIdentifier)
		{
		}

		protected virtual void RefreshSelected(string displayedSkin)
		{
		}

		protected void UpdateNotifications()
		{
		}
	}
}

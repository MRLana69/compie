using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class SkinnableItemGrid : MonoBehaviour, ISkinnableItemGrid
	{
		[SerializeField]
		private ScrollingGridController _gridController;

		[SerializeField]
		private SkinnableItemGridCell _gridCellPrefab;

		private SkinnableItemGridCell _selectedCell;

		private List<ISkinnableItem> _itemList;

		private Func<ISkinnableItem, bool> _itemFilter;

		private Comparison<ISkinnableItem> _itemSorter;

		[CompilerGenerated]
		private Action<IItemSkinIdentifier> m_OnHighlightedItemChanged;

		[CompilerGenerated]
		private Action<SkinnableItemGridCell> m_OnCellDoubleClicked;

		[CompilerGenerated]
		private Action<SkinnableItemGridCell> m_OnCellClicked;

		protected abstract IItemSkinIdentifier SelectedItemIdentifier { get; }

		private int ItemCount => 0;

		public IItemSkinIdentifier HighlightedItem { get; private set; }

		public event Action<IItemSkinIdentifier> OnHighlightedItemChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<SkinnableItemGridCell> OnCellDoubleClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<SkinnableItemGridCell> OnCellClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private ISkinnableItem GetItem(int index)
		{
			return null;
		}

		protected abstract List<ISkinnableItem> GetItems();

		private int GetHighlightedItemIndex()
		{
			return 0;
		}

		private bool MatchesHighlightedItem(ISkinnableItem obj)
		{
			return false;
		}

		private void BuildItemList()
		{
		}

		public virtual void BuildGrid(bool autoScroll = true)
		{
		}

		public virtual void RebuildGrid()
		{
		}

		public void CleanupGrid()
		{
		}

		public void HighlightSelectedItem()
		{
		}

		public void SetHighlightedItem(IItemSkinIdentifier identifier, bool notify = false)
		{
		}

		public ISkinnableItem GetHighlightedItem()
		{
			return null;
		}

		public void SetFilter(Func<ISkinnableItem, bool> itemFilter)
		{
		}

		public void SetSorter(Comparison<ISkinnableItem> itemSorter)
		{
		}

		protected virtual void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}

		private void SelectCell(SkinnableItemGridCell gridCell)
		{
		}

		public void HandleCellSelected(SkinnableItemGridCell gridCell)
		{
		}

		public void HandleCellCleanedUp(SkinnableItemGridCell gridCell)
		{
		}
	}
}

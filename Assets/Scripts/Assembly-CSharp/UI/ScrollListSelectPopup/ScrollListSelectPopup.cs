using System;
using System.Collections.Generic;
using UI.KScrollView;
using UI.Popups;
using UnityEngine;

namespace UI.ScrollListSelectPopup
{
	public class ScrollListSelectPopup : UIPopup
	{
		private class ScrollListSelectAdapter : ListAdapter<ScrollListPopupCell>
		{
			private ScrollListSelectPopup _scrollListSettingsPopup;

			private GameObject _scrollListTogglePrefab;

			private GameObject _scrollListSpacePrefab;

			private const int DEBUGSETTINGS_TOGGLE_PREFAB = 0;

			private const int DEBUGSETTINGS_BUTTON_PREFAB = 1;

			private const int DEBUGSETTINGS_SPACE_PREFAB = 2;

			public ScrollListSelectAdapter(List<ScrollListPopupCell> contentList, GameObject scrollListTogglePrefab, GameObject scrollListSpacePrefab, ScrollListSelectPopup screenReference)
				: base((List<ScrollListPopupCell>)null)
			{
			}

			public override int GetModelType(int index)
			{
				return 0;
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass)
			{
				return null;
			}
		}

		[SerializeField]
		private GameObject _scrollListTogglePrefab;

		[SerializeField]
		private GameObject _scrollListSpacePrefab;

		[SerializeField]
		private UISprite _popupBackground;

		private const int POPUP_MINIMUM_HEIGHT = 60;

		private const int POPUP_MAXIMUM_HEIGHT = 400;

		private const int CELL_HEIGHT_WITH_SPACE = 34;

		private List<ScrollListPopupCell> _contentList;

		private ScrollListSelectAdapter _adapter;

		[SerializeField]
		private ScrollView _scrollView;

		private Dictionary<string, string> _items;

		private Dictionary<string, bool> _indicators;

		private bool _multiSelect;

		private Action<Dictionary<string, string>> _callBack;

		private static ScrollListSelectPopup _instance;

		public static ScrollListSelectPopup instance => null;

		protected override void Init()
		{
		}

		public List<string> getSelected()
		{
			return null;
		}

		protected override void Show()
		{
		}

		public void Initialize(Dictionary<string, string> items, Action<Dictionary<string, string>> callback, List<string> selectedItems = null, bool multiSelect = false)
		{
		}

		protected override void Hide()
		{
		}

		private void SendCallBack()
		{
		}

		private void SetContentList(Dictionary<string, string> items)
		{
		}

		private void InsertToggle(string title, string id)
		{
		}

		private void InsertSpace()
		{
		}

		private void ResetList()
		{
		}

		private void OnClickContainer(GameObject go)
		{
		}

		private void AdjustPopupSize()
		{
		}

		private void RefreshScrollList()
		{
		}
	}
}

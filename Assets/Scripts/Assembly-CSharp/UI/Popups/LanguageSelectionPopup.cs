using System.Collections.Generic;
using Kiloo.Common.LocalizationManager;
using UI.KScrollView;
using UnityEngine;

namespace UI.Popups
{
	public class LanguageSelectionPopup : UIPopup
	{
		private class LanguageListAdapter : ListAdapter<Locale>
		{
			private GameObject _languageCell;

			private LanguageSelectionPopup _languagePopup;

			public LanguageListAdapter(List<Locale> list, GameObject cell, LanguageSelectionPopup popup)
				: base((List<Locale>)null)
			{
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
			{
				return null;
			}
		}

		private LanguageListAdapter _adapter;

		[SerializeField]
		private GameObject _languageCell;

		[SerializeField]
		private ScrollView _languageListView;

		[SerializeField]
		private UILabel _popupSubtitle;

		[SerializeField]
		private UILabel _popupTitle;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void UpdateLabels()
		{
		}

		private void OnClickContainer(GameObject go)
		{
		}
	}
}

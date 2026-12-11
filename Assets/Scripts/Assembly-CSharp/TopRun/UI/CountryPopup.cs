using System.Collections;
using System.Collections.Generic;
using UI.Generic.Layout;
using UI.KScrollView;
using UI.Popups;
using UnityEngine;

namespace TopRun.UI
{
	public class CountryPopup : UIPopup
	{
		private class CountryListAdapter : ListAdapter<Country>
		{
			private GameObject _countryCell;

			private CountryPopup _countryPopup;

			public CountryListAdapter(List<Country> countryList, GameObject cell, CountryPopup popup)
				: base((List<Country>)null)
			{
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
			{
				return null;
			}
		}

		[SerializeField]
		private ScrollView _countryListView;

		[SerializeField]
		private GameObject _countryCell;

		[SerializeField]
		private UILabel _popupTitle;

		[SerializeField]
		private UISprite _currentCountryFlag;

		[SerializeField]
		private UILabel _currentCountryName;

		[SerializeField]
		private UILabel _infoText;

		[SerializeField]
		private HorizontalLayout _currentCountryLayout;

		private CountryListAdapter _adapter;

		private bool _firstShow;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private IEnumerator DelayedSelect()
		{
			return null;
		}

		private void SelectCurrentCountry()
		{
		}

		protected override void Hide()
		{
		}

		private void TournamentChanged(object sender, TournamentChangedEventArgs eventArg)
		{
		}

		private void OnClickContainer(GameObject go)
		{
		}

		private void UpdatePopupUI()
		{
		}
	}
}

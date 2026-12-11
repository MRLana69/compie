using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChangeTopRunCountrySlice : Slice, IRecycleScrollingProvider
	{
		[SerializeField]
		private TMP_Text _currentCountryLabel;

		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private TopRunCountryButtonWidget _topRunCountryButtonWidget;

		[SerializeField]
		private Transform _widgetRoot;

		[SerializeField]
		private Animation _warningAnimation;

		[SerializeField]
		private ImageLoader _selectedCountryIcon;

		private TopRunData TopRunData => null;

		public override void PrepareShow()
		{
		}

		private void HandleOnSelectCountry(string country)
		{
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}

		public override void PrepareHide()
		{
		}
	}
}

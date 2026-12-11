using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UI.KScrollView;
using UI.Popups.AgeRestrictionPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class AgeRestrictionPopup : UIPopup
	{
		private const int YEAR_START = 1900;

		private const int YEAR_END = 2018;

		private const int INITIAL_YEAR = 2000;

		private const string DEFAULT_VALUE_MONTH = "----";

		private const string DEFAULT_VALUE_YEAR = "----";

		[SerializeField]
		private GameObject _ageCellPrefab;

		[SerializeField]
		private ScrollView _listViewMonth;

		[SerializeField]
		private ScrollView _listViewYear;

		[SerializeField]
		private UIWidget _characterModelGuideWidget;

		[SerializeField]
		private UIButtonOverlayOff _acceptButton;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _okLabel;

		private List<ListContentElement> _contentListMonth;

		private List<ListContentElement> _contentListYear;

		private CenterOnChild _centerOnChildMonth;

		private CenterOnChild _centerOnChildYear;

		private CharacterScreenController _character;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		public override void BackButtonPressed()
		{
		}

		public override void LoseFocus()
		{
		}

		public override void GainFocus()
		{
		}

		[UsedImplicitly]
		public void AcceptClicked()
		{
		}

		[UsedImplicitly]
		public void MonthArrowUpClicked()
		{
		}

		[UsedImplicitly]
		public void MonthArrowDownClicked()
		{
		}

		[UsedImplicitly]
		public void YearArrowUpClicked()
		{
		}

		[UsedImplicitly]
		public void YearArrowDownClicked()
		{
		}

		private static void ArrowClicked(bool up, CenterOnChild centerer, List<ListContentElement> content, ScrollView listView)
		{
		}

		private List<ListContentElement> CreateContentListMonth()
		{
			return null;
		}

		private List<ListContentElement> CreateContentListYear()
		{
			return null;
		}

		private void OnSelectionChanged()
		{
		}

		private bool IsValidDateTime(int year, int month)
		{
			return false;
		}

		private static bool TryParseDateTime(int year, int month, out DateTime dt)
		{
			dt = default;
			return false;
		}

		private void SetAcceptButtonActive(bool active)
		{
		}

		private static GameObject PlaceModelUnderAnchor(GameObject model, Transform anchor, int layer)
		{
			return null;
		}

		private static void PositionModelOnSprite(UIWidget tracker, GameObject objectToPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
		}

		private static void LogErr(string msg, UnityEngine.Object obj = null)
		{
		}
	}
}

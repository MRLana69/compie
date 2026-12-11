using NaughtyAttributes;
using UI.Footer;
using UI.Generic.Layout;
using UI.Pages;
using UnityEngine;

namespace UI.Screens
{
	public class ChallengesScreen : UIScreen
	{
		public enum PageIndex
		{
			DailyChallengePage = 0,
			MissionsPage = 1,
			WeeklyHuntPage = 2
		}

		[SerializeField]
		private UIWidget _footerGuideWidget;

		[SerializeField]
		private UIWidget _pageGuideWidget;

		[SerializeField]
		private Layout _footerLayout;

		[SerializeField]
		private FooterButton _footerButtonPrefab;

		[ReorderableList]
		[SerializeField]
		private Page[] _pagePrefabs;

		private Page[] _pages;

		private FooterButton[] _footerButtons;

		private static int _currentlySelectedPageIndex;

		public override bool BlocksCelebrationPopup()
		{
			return false;
		}

		public static void SetPageIndex(int newIndex)
		{
		}

		public static int GetPageIndex()
		{
			return 0;
		}

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void ActivatePage(int pageIndex, bool calledFromFooterButton)
		{
		}

		private string GetButtonName(PageIndex pageIndex)
		{
			return null;
		}

		private void LoadFooter()
		{
		}

		private void SelectFooterButton(int selectIndex)
		{
		}

		private void ChangePage(int index, bool calledFromFooterButton = false)
		{
		}

		public override string GetFlurryName()
		{
			return null;
		}
	}
}

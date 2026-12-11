using System.Collections.Generic;
using Info;
using UI.Generic.Layout;
using UI.Screens.UpgradeScreenInternal;
using UnityEngine;

namespace UI.Popups
{
	public class UpgradePopup : UIPopup
	{
		[SerializeField]
		private UILabel _header;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UpgradeContainer _upgradePrefab;

		[SerializeField]
		private Layout _contentLayout;

		private List<UpgradeContainer> _upgradeContainers;

		private const int SEGMENT_SPACING_HEIGHT = 13;

		private const int ELEMENT_SPACING_HEIGHT = 8;

		protected override float screenOffset => 0f;

		public override void BackButtonPressed()
		{
		}

		public override string GetFlurryName()
		{
			return null;
		}

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void RefreshContent()
		{
		}

		private void CreateUpgrades()
		{
		}

		private UpgradeContainer CreateUpgrade(UpgradeType upgradeType)
		{
			return null;
		}

		private void CreateSpacer(int height)
		{
		}
	}
}

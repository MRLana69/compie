using System.Collections.Generic;
using Info;
using UI.Generic.Layout;
using UI.Screens.UpgradeScreenInternal;
using UI.ShopInternal;
using UnityEngine;

namespace UI.Screens
{
	public class UpgradeScreen : UIScreen
	{
		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UpgradeContainer _upgradePrefab;

		[SerializeField]
		private Layout _contentLayout;

		[SerializeField]
		private SegmentDivider _segmentDividerPrefab;

		[SerializeField]
		private ShopHeader _shopHeaderPrefab;

		private List<UpgradeContainer> _upgradeContainers;

		private const int SEGMENT_SPACING_HEIGHT = 13;

		private const int ELEMENT_SPACING_HEIGHT = 8;

		private float _animationTime;

		private int _updatedAnimationTimeOnFrame;

		protected override void Init()
		{
		}

		private void HandleSafeArea()
		{
		}

		protected override void Show()
		{
		}

		private void RefreshContent()
		{
		}

		public override string GetFlurryName()
		{
			return null;
		}

		private void UpdateTimeIfNecessary()
		{
		}

		private void CreateHeader()
		{
		}

		private void CreateUpgrades()
		{
		}

		private void CreateSegmentDivider(SegmentDivider.SegmentDividerPayload payload)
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

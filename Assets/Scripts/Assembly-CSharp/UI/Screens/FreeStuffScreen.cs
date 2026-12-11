using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UI.Generic.Layout;
using UI.Screens.FreeStuffScreenInternal;
using UI.ShopInternal;
using UnityEngine;

namespace UI.Screens
{
	public class FreeStuffScreen : UIScreen
	{
		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private FreeStuffContainerBig _bigContainerPrefab;

		[SerializeField]
		private FreeStuffContainerSmall _smallContainerPrefab;

		[SerializeField]
		private FreeStuffSocialContainer _socialContainerPrefab;

		[SerializeField]
		private CoinEarnerVideoAds _dailyVideoPrefab;

		[SerializeField]
		private ShopHeader _shopHeaderPrefab;

		[SerializeField]
		private Layout _contentLayout;

		[SerializeField]
		private SegmentDivider _segmentDividerPrefab;

		[SerializeField]
		private Layout _smallContainerLayout;

		private const int SEGMENT_SPACING_HEIGHT = 16;

		private const int ELEMENT_SPACING_HEIGHT = 10;

		private List<Transform> _screenContent;

		private Layout _smallLayoutContainer;

		private bool _socialDeviderCreated;

		private bool _linkSpacerCreated;

		private bool _coinoffersShown;

		private bool _coinsForAdShowing;

		private bool _hoverBoardForAdShowing;

		private bool _headstartForAdShowing;

		private bool _scoreboosterForAdShowing;

		public static bool updateScreen;

		public static bool updateTvIcons;

		public static List<FreeStuffContainerSmall> tvIconsSmall;

		public static List<FreeStuffContainerBig> tvIconsBig;

		[CompilerGenerated]
		private static Action m_onGainFocus;

		private bool isVideoAdsSupported => false;

		public static event Action onGainFocus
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

		protected override void Init()
		{
		}

		private void SetUpdateScreen()
		{
		}

		private void HandleSafeArea()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public void Update()
		{
		}

		private void OnApplicationFocus(bool focus)
		{
		}

		private void CheckForScreenUpdate()
		{
		}

		public override void GainFocus()
		{
		}

		private void OfferWallRequestSuccess()
		{
		}

		private void RefreshContent()
		{
		}

		private void DeleteContent()
		{
		}

		private void CreateHeader()
		{
		}

		private void CreateContent()
		{
		}

		private void CreateSmallRewardForVideo()
		{
		}

		private void CreateSegmentDivider(SegmentDivider.SegmentDividerPayload payload)
		{
		}

		private void CreateSpacer(int height)
		{
		}

		private void CreateBigContainer(BigFreeStuffContainerPayload payload)
		{
		}

		private void CreateSmallContainer(SmallFreeStuffContainerPayload payload, Transform container)
		{
		}

		private Layout CreateSmallLayoutContainer()
		{
			return null;
		}

		private void CreateDailyVideoContent()
		{
		}

		private void CreateSocialLinkBar()
		{
		}

		private void CreateCustomLinkContent()
		{
		}

		private void CreateSocialLinkContent()
		{
		}

		private void CreateFacebookContent()
		{
		}
	}
}

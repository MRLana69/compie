using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class MainMenuCitySlice : BaseMainMenuSlice
	{
		[Serializable]
		public class SuccessBannerMapping
		{
			public ChallengeSuccessParameter SuccessParameter;

			public bool RequiresGameDataKey;

			public ChallengeSuccessBanner BannerPrefab;
		}

		[SerializeField]
		private ChallengeHeaderWidget _challengeHeader;

		[SerializeField]
		private RectTransform _successBannerRoot;

		[SerializeField]
		private SuccessBannerMapping[] _successBannerMapping;

		[SerializeField]
		private SYBOButton _backButton;

		private string _currentCity;

		private ChallengeInstanceData _challengeInstance;

		private NavigationManager NavigationManager => null;

		public override void PrepareShow()
		{
		}

		private void ShowChallengeSuccessBanner()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void ViewFullyShown()
		{
		}

		private void HandleBackButtonPressed()
		{
		}

		private void HandleLoadCitySuccess()
		{
		}
	}
}

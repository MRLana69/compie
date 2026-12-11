using System.Collections;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeLoadingSlice : Slice
	{
		private const string TravelingKey = "ui.loading.travelingTo";

		private const string ReturningKey = "ui.loading.returningTo";

		private const string LoadingKey = "ui.common.loading";

		private const string ReturningImageId = "logo_subway_surfers";

		private const string fallbackLoadingTip = "loadingTips.tip_01.tip";

		[SerializeField]
		private TextMeshProLocalized _headerLabel;

		[SerializeField]
		private TextMeshProLocalized _loadingLabel;

		[SerializeField]
		private TextMeshProLocalized _tipLabel;

		[SerializeField]
		private ImageLoader _mainImageLoader;

		[SerializeField]
		private ProgressBar _progressBar;

		[SerializeField]
		private float _minTimeToShow;

		private ChallengeInstanceData _currentChallenge;

		private ChallengeUIData _uiData;

		private TravelingStateInfo _stateInfo;

		private string _currentCityID;

		private string _requestCityID;

		private string _currentTipKey;

		private string _currentTravelToKey;

		private string _currentReturnToKey;

		private bool _isReturning;

		private bool _loadingStarted;

		private ThemeSystem _themeSystem;

		private Coroutine _travelAfterXSecondsCoroutine;

		protected override void Awake()
		{
		}

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void UpdateSlice()
		{
		}

		private void HandleTravelCompleted(string city)
		{
		}

		private void TryToLoadCity()
		{
		}

		private void SetTitle()
		{
		}

		private string GetRandomLoadingTip()
		{
			return null;
		}

		private string GetRandomTravelingString()
		{
			return null;
		}

		private string GetRandomReturningString()
		{
			return null;
		}

		private string GetRandomLocalizationKey(string[] keys, string fallback)
		{
			return null;
		}

		private IEnumerator TravelAfterXSeconds()
		{
			return null;
		}

		private string GetLocalizedHeader()
		{
			return null;
		}

		private string GetLocalizedTravelingText()
		{
			return null;
		}

		private bool IsChangingCity()
		{
			return false;
		}

		private string GetLocalizedTip()
		{
			return null;
		}
	}
}

using System.Threading;
using System.Threading.Tasks;
using SYBO.Ads.Data;
using SYBO.Ads.RewardedAd;
using SYBO.Ads.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AdManagerDebugItem : BaseDebugItem, IRewardedAdListener
	{
		[SerializeField]
		private VerticalLayoutGroup _panelLayoutGroup;

		[SerializeField]
		private TextMeshProUGUI _labelAppId;

		[SerializeField]
		private TextMeshProUGUI _labelSegment;

		[SerializeField]
		private GameObject _userDataWarning;

		[SerializeField]
		private AdAdapterToggle _toggleFacebook;

		[SerializeField]
		private GameObject _labelFacebookLogin;

		[SerializeField]
		private TextMeshProUGUI _lastInfoAboutAds;

		[SerializeField]
		private TextMeshProUGUI _lastAdapter;

		private TaskScheduler _mainTaskScheduler;

		private InterstitialAd _interstitialAd;

		private CancellationTokenSource _rewardedVideoTokenSource;

		protected override void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnAdImpression(ImpressionData data)
		{
		}

		private void Start()
		{
		}

		private void Resize()
		{
		}

		public void ValidateIntegration()
		{
		}

		public void TriggerInsterstitial()
		{
		}

		public void TriggerRV()
		{
		}

		private void OnAdResponse(AdResponse obj)
		{
		}

		public void OnRewardedAdClosed(RewardedAdStatus status, Placement placement)
		{
		}

		public void OnRewardedAdWatchFailure()
		{
		}
	}
}

using UnityEngine;

namespace Kiloo.Monetization.MobVista.Internal
{
	public class MobVistaAndroid : MobVistaPlatformBridgeBase
	{
		private const string CALLBACK_RECEIVER_NAME = "MobVistaAndroidVideoAdsReceiver";

		private AndroidJavaObject _androidBridge;

		protected override string platform => null;

		public override void Initialize(string appId, string sdkKey, bool consent)
		{
		}

		public override bool IsFullScreenAdLoaded(string placementId)
		{
			return false;
		}

		public override void LoadFullScreenAd(string placementId)
		{
		}

		public override void ShowFullScreenAd(string placementId)
		{
		}

		public override bool IsInterstitialAdLoaded(string placementId)
		{
			return false;
		}

		public override void LoadInterstitialAd(string placementId)
		{
		}

		public override void ShowInterstitialAd(string placementId)
		{
		}

		public override void EnableDebugLogs()
		{
		}

		public override void DisableDebugLogs()
		{
		}

		public void CallBackOnLoaded(string placementId)
		{
		}

		public static MobVistaAndroid CreatePlugin()
		{
			return null;
		}
	}
}

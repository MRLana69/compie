namespace Kiloo.Monetization.MobVista.Internal
{
	public class MobVistaIos : MobVistaPlatformBridgeBase
	{
		private const string CALLBACK_RECEIVER_NAME = "MobVistaIOSVideoAdsReceiver";

		protected override string platform => null;

		private static void mobVistaSdkPluginInitialize(string appId, string sdkKey, bool consent)
		{
		}

		private static void mobVistaVideoAdsPluginInitialize()
		{
		}

		private static bool mobVistaVideoAdsPluginIsFullScreenAdLoaded(string placementId)
		{
			return false;
		}

		private static void mobVistaVideoAdsPluginLoadFullScreenAd(string placementId)
		{
		}

		private static void mobVistaVideoAdsPluginShowFullScreenAd(string placementId)
		{
		}

		private static void mobVistaVideoAdsPluginEnableDebugLogs()
		{
		}

		private static void mobVistaVideoAdsPluginDisableDebugLogs()
		{
		}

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

		public static MobVistaIos CreatePlugin()
		{
			return null;
		}
	}
}

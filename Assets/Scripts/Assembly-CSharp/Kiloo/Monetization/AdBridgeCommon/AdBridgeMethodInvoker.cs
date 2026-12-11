using Kiloo.Common.Ads;
using UnityCommon.Kiloo.Monetization.AdBridgeCommon.MethodInvokers;

namespace Kiloo.Monetization.AdBridgeCommon
{
	public class AdBridgeMethodInvoker
	{
		private const string INITIALIZE_METHOD_NAME = "initialize";

		private const string SET_CALLBACK_RECEIVER_NAME_METHOD_NAME = "setUnityCallbackReceiverName";

		private const string ENABLE_DEBUG_LOGS_METHOD_NAME = "enableDebugLogs";

		private const string DISABLE_DEBUG_LOGS_METHOD_NAME = "disableDebugLogs";

		private const string LOAD_VIDEO_AD_METHOD_NAME = "redirectAndLogLoadVideoAdCall";

		private const string SHOW_VIDEO_AD_METHOD_NAME = "redirectAndLogShowVideoAdCall";

		private const string IS_VIDEO_AD_LOADED_METHOD_NAME = "redirectAndLogIsVideoAdLoadedCall";

		private const string LOAD_INTERSTITIAL_METHOD_NAME = "redirectAndLogLoadInterstitialCall";

		private const string SHOW_INTERSTITIAL_METHOD_NAME = "redirectAndLogShowInterstitialCall";

		private const string IS_INTERSTITIAL_LOADED_METHOD_NAME = "redirectAndLogIsInterstitialLoadedCall";

		protected IMethodInvoker _methodInvoker;

		protected AbstractAdProvider _adProvider;

		public AdBridgeLogger adBridgeLogger { get; set; }

		public void Initialize(string classPath, AbstractAdProvider adProvider)
		{
		}

		protected bool IsInitialized()
		{
			return false;
		}

		protected IMethodInvoker CreatePlatformMethodInvoker(string classPath)
		{
			return null;
		}

		public void OnInitialize(object[] initializeParams)
		{
		}

		public void SetCallbackReceiverName(string callbackReceiverName)
		{
		}

		public void EnableDebugLogs()
		{
		}

		public void DisableDebugLogs()
		{
		}

		public void LoadVideoAd(string placementId)
		{
		}

		public void ShowVideoAd(string placementId)
		{
		}

		public bool IsVideoAdLoaded(string placementId)
		{
			return false;
		}

		public bool IsInterstitialLoaded(string placementId)
		{
			return false;
		}

		public void LoadInterstitial(string placementId)
		{
		}

		public void ShowInterstitial(string placementId)
		{
		}

		protected void Log(string message)
		{
		}
	}
}

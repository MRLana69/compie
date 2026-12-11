using System.Collections.Generic;
using Kiloo.Common.Ads;
using Kiloo.Monetization.AdBridgeCommon;
using Kiloo.Monetization.SuperAwesome.Internal;
using UnityEngine;

namespace Kiloo.Monetization.Vungle.Internal
{
	public class VungleAdBridge : AdBridgeBase<VungleCallbackReceiver, AdBridgeMethodInvoker>
	{
		private Dictionary<RuntimePlatform, AdBridgePlatformData> _adBridgePlatformDataEntries;

		protected override bool isLoggingEnabled => false;

		protected override Dictionary<RuntimePlatform, AdBridgePlatformData> adBridgePlatformDataEntries => null;

		public VungleAdBridge(AbstractAdProvider adProvider)
			: base((AbstractAdProvider)null)
		{
		}
	}
}

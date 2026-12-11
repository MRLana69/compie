using System.Collections.Generic;
using Kiloo.Common.Ads;
using Kiloo.Monetization.AdBridgeCommon;
using Kiloo.Monetization.SuperAwesome.Internal;
using UnityEngine;

namespace Kiloo.Monetization.SuperAwesome
{
	public class SuperAwesomeAdBridge : AdBridgeBase<AdBridgeCallbackReceiver, SuperAwesomeMethodInvoker>
	{
		protected override bool isLoggingEnabled => false;

		protected override Dictionary<RuntimePlatform, AdBridgePlatformData> adBridgePlatformDataEntries => null;

		public SuperAwesomeAdBridge(AbstractAdProvider adProvider)
			: base((AbstractAdProvider)null)
		{
		}
	}
}

using System.Collections.Generic;
using Kiloo.Common.Ads;

namespace AdHandling.AdConstants.Internal
{
	public class AdConstantsKindleRestricted : IAdConstants
	{
		public bool isRestricted => false;

		public string AdColonyAppId => null;

		public string TapJoyAppId => null;

		public string TapJoyAppKey => null;

		public string ChartboostAppId => null;

		public string ChartboostAppSignature => null;

		public string InmobiAccountId => null;

		public string VungleAppId => null;

		public string SupersonicAppId => null;

		public string MobVistaAppId => null;

		public string MobVistaAppSdkKey => null;

		public Dictionary<AdLocationInfo, string> SuperAwesomeCacheIDs => null;
	}
}

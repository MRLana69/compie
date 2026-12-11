using System.Collections.Generic;
using Kiloo.Common.Ads;

namespace AdHandling.AdConstants.Internal
{
	public class AdConstantsAndroid_TEST : IAdConstants
	{
		private readonly Dictionary<AdCacheSlotInfo, string> _adColonyCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _tapjoyCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _chartboostCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _inmobiCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _vungleCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _supersonicCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _facebookCacheIDs;

		private readonly Dictionary<AdCacheSlotInfo, string> _mobvistaCacheIDs;

		public bool isRestricted => false;

		public string AdColonyAppId => null;

		public Dictionary<AdCacheSlotInfo, string> AdColonyCacheIDs => null;

		public string TapJoyAppId => null;

		public string TapJoyAppKey => null;

		public Dictionary<AdCacheSlotInfo, string> TapJoyCacheIDs => null;

		public string ChartboostAppId => null;

		public string ChartboostAppSignature => null;

		public Dictionary<AdCacheSlotInfo, string> ChartboostCacheIDs => null;

		public string InmobiAccountId => null;

		public Dictionary<AdCacheSlotInfo, string> InmobiCacheIDs => null;

		public string VungleAppId => null;

		public Dictionary<AdCacheSlotInfo, string> VungleCacheIDs => null;

		public string SupersonicAppId => null;

		public Dictionary<AdCacheSlotInfo, string> SupersonicCacheIDs => null;

		public Dictionary<AdCacheSlotInfo, string> FacebookCacheIDs => null;

		public Dictionary<AdCacheSlotInfo, string> MobVistaCacheIDs => null;

		public string MobVistaAppId => null;

		public string MobVistaAppSdkKey => null;
	}
}

using System;
using System.Runtime.CompilerServices;
using AdHandling.AdConstants.Internal;

namespace AdHandling.AdConstants
{
	public class AdConstants : IAdConstants
	{
		private IAdConstants _constants;

		private static AdConstants _instance;

		[CompilerGenerated]
		private static Action m_constantsChanged;

		public static AdConstants instance => null;

		public static string FlurryApiKey => null;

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

		public static event Action constantsChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private AdConstants()
		{
		}

		private void SetPlatformDependentConstants()
		{
		}
	}
}

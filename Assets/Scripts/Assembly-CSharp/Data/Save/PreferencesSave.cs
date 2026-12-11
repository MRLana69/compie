namespace Data.Save
{
	public class PreferencesSave : DataManager<PreferencesSave>
	{
		public static bool neverAskForRating
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static string language
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool soundEffectsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool musicEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool topRunChallengersEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool remoteNotificationsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int localNotificationsEnabled
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool cloudSaveOptedOut
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}

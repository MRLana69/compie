using System;
using System.Collections.Generic;

namespace Data.Save
{
	public class AnalyticsSave : DataManager<AnalyticsSave>
	{
		public static bool hasLoggedStaticData
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static float analyticsSamplingKey
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static DateTime lastLoggedDailyData
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime abTestLastDailyEventsReportDate
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static string abTestPlayerSeed
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string abTestTagData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string flurryUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string syboUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool hasLoggedGameCenterLogin
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasLoggedFacebookLogin
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static Dictionary<string, int> hasLoggedFlurryDailyEventSocial
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}

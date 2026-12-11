using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Calendar;

namespace SYBO.Subway.Analytics
{
	public class CalendarSharedEvent : SharedFeatureBaseEvent
	{
		private const string FeatureId = "dailyLogin";

		public static SharedFeatureBaseEvent AsClaim(CalendarInstanceData calendar, CalendarClaimMethod claimMethod, int tierIndex)
		{
			return null;
		}

		public static SharedFeatureBaseEvent AsMegaRewardClaim(CalendarInstanceData calendar, CalendarClaimMethod claimMethod, int tierIndex)
		{
			return null;
		}

		private CalendarSharedEvent(string name)
			: base(null)
		{
		}

		private static SharedFeatureClaimType GetClaimType(CalendarClaimMethod claimMethod)
		{
			return SharedFeatureClaimType.Default;
		}
	}
}

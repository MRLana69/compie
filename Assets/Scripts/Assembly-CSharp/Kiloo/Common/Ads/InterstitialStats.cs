using System.Collections.Generic;
using JetBrains.Annotations;

namespace Kiloo.Common.Ads
{
	public class InterstitialStats
	{
		public Dictionary<string, string> listVersionForID;

		public int seenThisHour { get; set; }

		public int currentHour { get; set; }

		public int seenThisDay { get; set; }

		public int currentDay { get; set; }

		public bool hasSeenFirstInterstitial { get; set; }

		private int actualCurrentHour => 0;

		private int actualCurrentDay => 0;

		[UsedImplicitly]
		public InterstitialStats()
		{
		}

		public bool ReachedLimit(IAdSettingsProvider settings)
		{
			return false;
		}

		public bool ReachedHourlyLimit(IAdSettingsProvider settings)
		{
			return false;
		}

		public bool ReachedDailyLimit(IAdSettingsProvider settings)
		{
			return false;
		}

		public bool HasVersionChangedForList(string waterfallID, string newVersion)
		{
			return false;
		}

		private void CheckTime()
		{
		}

		public void IncrementShowCount()
		{
		}
	}
}

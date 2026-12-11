using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class SessionData
	{
		public Dictionary<string, SessionAdDataGroup> RewardedVideoPlacements;

		public Dictionary<string, SessionAdDataGroup> InterstitialPlacements;

		[NonSerialized]
		public List<long> RewardedAdLoadingTime;

		public bool HasData()
		{
			return false;
		}

		public void AddRewardedAdLoadingTime(long time)
		{
		}

		public void AddRewardedAdRequested(string placement)
		{
		}

		public void AddInterstitialRequested(string placement)
		{
		}

		public void AddRewardedAdVisualized(string placement)
		{
		}

		public void AddRewardedAdImpression(string placement)
		{
		}

		public void AddInterstitialImpression(string placement)
		{
		}

		private void CountImpressionInto(Dictionary<string, SessionAdDataGroup> data, string placement)
		{
		}

		private void CountRequested(Dictionary<string, SessionAdDataGroup> data, string placement)
		{
		}

		private void CountVisualizedInto(Dictionary<string, SessionAdDataGroup> data, string placement)
		{
		}

		private SessionAdDataGroup GetGroup(Dictionary<string, SessionAdDataGroup> data, string placement)
		{
			return null;
		}

		public long GetAverageLoadingTime()
		{
			return 0L;
		}

		public void Clean()
		{
		}
	}
}

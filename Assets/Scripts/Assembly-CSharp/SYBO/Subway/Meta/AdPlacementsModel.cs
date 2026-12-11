using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class AdPlacementsModel : ModelBase
	{
		public const string FilePath = "ad_placements.json";

		[DataMember]
		public int DailyVideoRewardIndex;

		[DataMember]
		public uint DailyVideoRewardsSeed;

		[DataMember]
		public AdPlacementsViews AdPlacementsDailyViews;

		[DataMember]
		public InterstitialViews InterstitialViews;

		[DataMember]
		public int TotalDailyCount;

		[DataMember]
		public DateTime MultipleReviveTimestamp;

		[DataMember]
		public int MultipleReviveCount;

		public override string Identifier => null;

		public override string FileName => null;

		public void UpdateVisualizations(string adPlacementId)
		{
		}

		public void DailyVideoWatched()
		{
		}

		public void ResetDailyVideoRewardIndex()
		{
		}

		public void Reset()
		{
		}

		public void InterstitialShownAt(DateTime nowTime)
		{
		}

		public void TrySetDailyVideoSeed(long clientTime)
		{
		}

		public int GetMultipleReviveCount(DateTime nowTime)
		{
			return 0;
		}

		public void UseMultipleRevive()
		{
		}
	}
}

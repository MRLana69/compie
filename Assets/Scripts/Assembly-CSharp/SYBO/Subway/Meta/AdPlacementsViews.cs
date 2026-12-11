using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class AdPlacementsViews
	{
		[DataMember]
		public Dictionary<string, int> AdsShown;

		[DataMember]
		public DateTime LastCapReset;

		[DataMember]
		public DateTime LastTimeShown;

		public void AddVisualization(string adPlacementId, DateTime time)
		{
		}

		public void Reset(DateTime time)
		{
		}

		public void Reset(string placementId)
		{
		}

		public int GetAdsShown(string placementId)
		{
			return 0;
		}
	}
}

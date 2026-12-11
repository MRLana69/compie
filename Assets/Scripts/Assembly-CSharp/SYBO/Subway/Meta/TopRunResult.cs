using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class TopRunResult
	{
		public int Week { get; set; }

		public string CountryID { get; set; }

		public long Score { get; set; }

		public int Rank { get; set; }

		public string BracketId { get; set; }

		public List<RewardItemData> Rewards { get; set; }
	}
}

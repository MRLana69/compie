using System.Collections.Generic;

namespace SYBO.Subway
{
	public class ItemScoreMultiplierMap : IMultiplierProvider
	{
		private Dictionary<string, List<AddedScoreMultiplier>> _multipliers;

		public void AddScoreMultiplier(string itemId, AddedScoreMultiplier multiplier)
		{
		}

		public void ClearMultipliers()
		{
		}

		public IReadOnlyList<AddedScoreMultiplier> GetMultipliers(string itemId)
		{
			return null;
		}

		public int GetTotalMultiplierValue(string itemId)
		{
			return 0;
		}

		public int GetEventMultiplierValue(string itemId, string eventId)
		{
			return 0;
		}
	}
}

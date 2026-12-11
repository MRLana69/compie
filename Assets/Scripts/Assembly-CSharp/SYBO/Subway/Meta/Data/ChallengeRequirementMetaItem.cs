using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ChallengeRequirementMetaItem
	{
		public int Index;

		public string ID;

		public int LimitRuns;

		public bool Tryable;

		public int Cooldown;

		public List<int> SkipCostKeys;

		public List<Currency> AlternativeSkipCost;
	}
}

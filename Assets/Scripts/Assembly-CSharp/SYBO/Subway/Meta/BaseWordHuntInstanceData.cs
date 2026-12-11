using System;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public abstract class BaseWordHuntInstanceData
	{
		public DateTime NextWordTime { get; set; }

		public string CurrentWord { get; set; }

		public RewardItemData CurrentReward { get; set; }

		protected abstract int CurrentLetterIndex { get; }

		public int WordHuntTimeLeft => 0;

		public bool HasCompletedHunt => false;

		public char? GetCurrentLetter()
		{
			return null;
		}
	}
}

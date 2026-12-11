using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class RunSessionData
	{
		public CharacterOutfitIdentifier CharacterInRun;

		public string HoverboardInRun;

		public float Distance;

		public PendingLootboxes LootboxQueue;

		public RunVariableGroup Points;

		public RunVariableGroup Coins;

		public RunVariableGroup EndGamePoints;

		private long _prevPoints;

		public int TotalCoins => 0;

		public int AvailableKeysForUse { get; private set; }

		public int AvailableCoinsForUse { get; private set; }

		public int BonusCoins { get; private set; }

		public int MultiplierUsed { get; private set; }

		public int PrevPointsEarned => 0;

		public bool IsNewHighScore { get; private set; }

		public bool PausedRunOnce { get; set; }

		public bool HoverboardActive { get; set; }

		public void Initialize()
		{
		}

		public void AddCoins(int coins)
		{
		}

		public void AddKeys(int keys)
		{
		}

		public void SetHoverboardActive(bool active)
		{
		}

		public int ConsumeKeysAndGetRemaining(int keys)
		{
			return 0;
		}

		public int ConsumeCoinsAndGetRemaining(int coins)
		{
			return 0;
		}

		public void AddLootbox(string id, int priority)
		{
		}

		public void AddBonusCoins(int coins)
		{
		}

		public void AddPoints(float points)
		{
		}

		public void SetEndGameScore(int multiplier)
		{
		}

		public void ResetNewHighscore()
		{
		}

		public void Reset()
		{
		}
	}
}

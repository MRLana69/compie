using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class RunSummaryEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public int GameID;

		[SerializeField]
		public long Score;

		[SerializeField]
		public short HeadStartsUsed;

		[SerializeField]
		public int HoverboardsUsed;

		[SerializeField]
		public int ScoreMultiplierCollected;

		[SerializeField]
		public int ScoreMultiplierSpawned;

		[SerializeField]
		public short ScoreBoosterUsed;

		[SerializeField]
		public long CoinsCollected;

		[SerializeField]
		public long CoinsCollectedRaw;

		[SerializeField]
		public long CoinsSpawned;

		[SerializeField]
		public int CoinMagnetsCollected;

		[SerializeField]
		public int CoinMagnetsSpawned;

		[SerializeField]
		public int JetpacksCollected;

		[SerializeField]
		public int JetpacksSpawned;

		[SerializeField]
		public int SuperSneakersCollected;

		[SerializeField]
		public int SuperSneakersSpawned;

		[SerializeField]
		public int MysteryBoxesCollected;

		[SerializeField]
		public int MysteryBoxesSpawned;

		[SerializeField]
		public int SuperMysteryBoxesCollected;

		[SerializeField]
		public int SuperMysteryBoxesSpawned;

		[SerializeField]
		public int KeysCollected;

		[SerializeField]
		public int KeysSpawned;

		[SerializeField]
		public int DailyLettersCollected;

		[SerializeField]
		public int DailyLettersSpawned;

		[SerializeField]
		public int CharacterLettersCollected;

		[SerializeField]
		public int CharacterLettersSpawned;

		[SerializeField]
		public int TokensCollected;

		[SerializeField]
		public int TokensSpawned;

		[SerializeField]
		public int PogoSticksSpawned;

		[SerializeField]
		public int PogoSticksCollected;

		[SerializeField]
		public int MysteryPowerupsSpawned;

		[SerializeField]
		public int MysteryPowerupHoverboardsCollected;

		[SerializeField]
		public int MysteryPowerupDoubleCoinsCollected;

		[SerializeField]
		public int MysteryPowerupDoubleJumpsCollected;

		[SerializeField]
		public int MysteryPowerupPlusMultipliersCollected;

		[SerializeField]
		public int NumberOfStumbles;

		[SerializeField]
		public int Framerate;

		public override string EventName => null;
	}
}

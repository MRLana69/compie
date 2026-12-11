using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class GameStartedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public int GameID;

		[SerializeField]
		public string Character;

		[SerializeField]
		public string CharacterOutfit;

		[SerializeField]
		public string Board;

		[SerializeField]
		public string BoardAbilityTypesAdded;

		[SerializeField]
		public string BoardAbilityDescriptionsAdded;

		[SerializeField]
		public short PlayerLevel;

		[SerializeField]
		public long HighScore;

		[SerializeField]
		public long CoinBalance;

		[SerializeField]
		public long KeyBalance;

		[SerializeField]
		public long HoverboardBalance;

		[SerializeField]
		public long HeadStartBalance;

		[SerializeField]
		public long ScoreBoosterBalance;

		public override string EventName => null;
	}
}

using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class JoinedSampleEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly int Source;

		[SerializeField]
		public readonly long SourceId;

		[SerializeField]
		public readonly string AggregatedDataCompleteness;

		[SerializeField]
		public readonly int DaysPlayed;

		[SerializeField]
		public readonly int SessionCount;

		[SerializeField]
		public readonly int KeysBalance;

		[SerializeField]
		public readonly int KeysReceived;

		[SerializeField]
		public readonly int CoinsBalance;

		[SerializeField]
		public readonly int CoinsReceived;

		[SerializeField]
		public readonly int MissingKeysCount;

		[SerializeField]
		public readonly int MissingCoinsCount;

		[SerializeField]
		public readonly int HighScore;

		public override string EventName => null;

		public JoinedSampleEvent(JoinedSampleSource source, long sourceId, AggregatedDataTracking.DataCompleteness aggregatedDataCompleteness, int daysPlayed, int sessionCount, int keysBalance, int keysReceived, int coinsBalance, int coinsReceived, int missingKeysCount, int missingCoinsCount, int highscore)
		{
		}
	}
}

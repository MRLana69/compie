using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwaySessionStartedEvent : SessionStartedEvent, ISubwayBaseEvent
	{
		[SerializeField]
		public long HighScore;

		[SerializeField]
		public long CoinBalance;

		[SerializeField]
		public long KeyBalance;

		public int SessionEventId => 0;
	}
}

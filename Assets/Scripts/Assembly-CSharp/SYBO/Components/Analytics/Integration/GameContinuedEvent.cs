using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class GameContinuedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public int GameID;

		[SerializeField]
		public int AutoRevive;

		[SerializeField]
		public int RevivedWithAdds;

		[SerializeField]
		public int AdsAvailable;

		[SerializeField]
		public int AdsFailed;

		public override string EventName => null;

		public GameContinuedEvent(int gameIdInSession, bool autoRevived, bool revivedWithAds, bool adsWasAvailable, bool adsFailed)
		{
		}
	}
}

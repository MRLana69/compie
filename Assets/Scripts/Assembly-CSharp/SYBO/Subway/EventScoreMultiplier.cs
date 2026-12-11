using System;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class EventScoreMultiplier : AddedScoreMultiplier
	{
		private LiveEventsManager _liveEventsController;

		public string EventId { get; set; }

		public EventScoreMultiplier(LiveEventsManager liveEventsController)
		{
		}

		public string GetEventName()
		{
			return null;
		}

		public DateTime GetExpiryDate()
		{
			return default;
		}
	}
}

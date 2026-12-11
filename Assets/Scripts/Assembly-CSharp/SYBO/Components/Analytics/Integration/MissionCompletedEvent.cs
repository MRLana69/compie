using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class MissionCompletedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly string MissionSet;

		[SerializeField]
		public readonly short MissionIndex;

		[SerializeField]
		public readonly long SourceId;

		public override string EventName => null;

		public MissionCompletedEvent(string missionSet, short missionIndex, long sourceId)
		{
		}
	}
}

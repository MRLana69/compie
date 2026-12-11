using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class DevSessionStartedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly string OnlineSettings;

		[SerializeField]
		public readonly string Branch;

		[SerializeField]
		public readonly int Revision;

		[SerializeField]
		public readonly int Modifications;

		public override string EventName => null;

		public DevSessionStartedEvent(string onlineSettings, string branch, int revision, bool modifications)
		{
		}
	}
}

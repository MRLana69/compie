using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class JoinedABTestEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly string Tag;

		[SerializeField]
		public readonly int SegmentIndex;

		public override string EventName => null;

		public JoinedABTestEvent(string tag, int segmentIndex)
		{
		}
	}
}

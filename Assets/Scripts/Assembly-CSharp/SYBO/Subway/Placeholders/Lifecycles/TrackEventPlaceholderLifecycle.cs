using SYBO.Subway.Level.TrackEvents;
using UnityEngine;

namespace SYBO.Subway.Placeholders.Lifecycles
{
	public class TrackEventPlaceholderLifecycle : PlaceholderLifecycle
	{
		[SerializeField]
		private TrackEvent _trackEvent;

		protected override void Initialize()
		{
		}

		private void OnDestroy()
		{
		}

		private void TrackEvent_Launching()
		{
		}

		private void TrackEvent_Stopped()
		{
		}
	}
}

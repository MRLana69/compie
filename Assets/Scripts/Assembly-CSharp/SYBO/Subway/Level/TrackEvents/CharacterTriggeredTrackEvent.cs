using System;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public abstract class CharacterTriggeredTrackEvent : TrackEvent
	{
		[SerializeField]
		protected CharacterPassTrigger _trigger;

		public TrackEventTrigger Trigger => null;

		protected override void Initialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void CharacterPassTrigger_Triggered(object sender, EventArgs e)
		{
		}
	}
}

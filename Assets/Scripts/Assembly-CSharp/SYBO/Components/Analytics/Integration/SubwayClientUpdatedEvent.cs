using System;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwayClientUpdatedEvent : ClientUpdatedEvent, ISubwayBaseEvent
	{
		[SerializeField]
		protected string KilooUserID;

		[SerializeField]
		protected string FirstStartupAt;

		public SubwayClientUpdatedEvent(string kilooUserID, string platformConfig, DateTime firstStartupAt)
		{
		}
	}
}

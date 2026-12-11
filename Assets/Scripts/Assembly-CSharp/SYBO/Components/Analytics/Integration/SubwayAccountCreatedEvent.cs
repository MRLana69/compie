using System;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwayAccountCreatedEvent : AccountCreatedEvent, ISubwayBaseEvent
	{
		[SerializeField]
		protected string KilooUserID;

		[SerializeField]
		protected string FirstStartupAt;

		public string KilooId => null;

		public SubwayAccountCreatedEvent(string kilooUserID, string platformConfig, DateTime firstStartupAt)
		{
		}
	}
}

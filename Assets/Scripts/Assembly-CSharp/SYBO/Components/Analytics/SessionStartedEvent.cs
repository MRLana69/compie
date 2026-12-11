using System;
using UnityEngine;

namespace SYBO.Components.Analytics
{
	public class SessionStartedEvent : AnalyticsEvent
	{
		[SerializeField]
		protected int _sessionID;

		public static Func<int> GetIncrementedSessionID;

		public int SessionId => 0;

		public override string EventName => null;
	}
}

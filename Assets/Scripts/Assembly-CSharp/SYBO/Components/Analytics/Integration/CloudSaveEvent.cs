using System;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class CloudSaveEvent : DeviceInfoEvent
	{
		[SerializeField]
		public readonly int Action;

		[SerializeField]
		public readonly string TargetUid;

		public new static Func<string> GetUserID;

		public override string EventName => null;

		public CloudSaveEvent(int action, string targetUid = null)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}

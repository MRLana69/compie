using System;
using UnityEngine.Events;

namespace SYBO.Common
{
	[Serializable]
	public class EventChannelWrapper
	{
		public EventChannel Channel;

		public UnityEvent Event;
	}
}

using System;
using SYBO.RunnerCore.Powers;
using UnityEngine.Events;

namespace SYBO.Subway
{
	[Serializable]
	public class UnityEventPowerupPickedUp : UnityEvent<UnityEventPowerupPickedUp.EventArgs>
	{
		public struct EventArgs
		{
			public PowerConfig Config;
		}
	}
}

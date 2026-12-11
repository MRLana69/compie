using System;
using SYBO.RunnerCore.Entities;
using UnityEngine.Events;

namespace SYBO.Subway
{
	[Serializable]
	public class UnityEventEntityPickedUp : UnityEvent<UnityEventEntityPickedUp.EventArgs>
	{
		public struct EventArgs
		{
			public EntityController Entity;
		}
	}
}

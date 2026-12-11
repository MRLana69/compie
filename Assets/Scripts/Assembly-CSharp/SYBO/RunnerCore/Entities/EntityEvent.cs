using System;
using UnityEngine.Events;

namespace SYBO.RunnerCore.Entities
{
	[Serializable]
	public class EntityEvent : UnityEvent<EntityController>
	{
	}
}

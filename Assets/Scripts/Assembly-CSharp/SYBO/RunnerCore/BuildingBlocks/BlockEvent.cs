using System;
using UnityEngine.Events;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[Serializable]
	public class BlockEvent : UnityEvent<Block>
	{
	}
}

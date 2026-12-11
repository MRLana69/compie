using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class BoundarySlotAssetType : ThemedAssetType
	{
		public int CellDepth;

		public ChunkBoundarySlot.SideType Side;
	}
}

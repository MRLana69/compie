using System;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[Serializable]
	public class ChunkBoundarySlot
	{
		public enum SideType
		{
			Left = 0,
			Right = 1
		}

		public SideType Side;

		public Vector3i Offset;

		public BoundarySlotAssetType Constraint;

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(ChunkBoundarySlot other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}

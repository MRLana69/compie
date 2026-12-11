using System;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[Serializable]
	public class BoundarySlotStreak
	{
		public ChunkBoundarySlot.SideType Side;

		public Vector3i StartOffset;

		public BoundarySlotAssetType Constraint;

		public int Length;

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(BoundarySlotStreak other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}

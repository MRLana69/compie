using System;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class ConstraintPair
	{
		[SerializeField]
		public BoundarySlotAssetType Left;

		[SerializeField]
		public BoundarySlotAssetType Right;

		public BoundarySlotAssetType GetConstraint(ChunkBoundarySlot.SideType side)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}

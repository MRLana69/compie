using System;
using SYBO.RunnerCore.BuildingBlocks;

namespace SYBO.Subway
{
	[Serializable]
	public class BoundaryTransitionInfo
	{
		public static BoundaryTransitionInfo Default;

		public BoundarySlotAssetType BoundaryType;

		public ThemedAsset AssetType;

		public TransitionType Transition;

		public float Probability;

		public BoundarySlotAssetType[] Exceptions;
	}
}

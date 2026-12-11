using System;
using SYBO.RunnerCore.BuildingBlocks;

namespace SYBO.Subway
{
	[Serializable]
	public class BoundaryTrackInfo
	{
		public static BoundaryTrackInfo Default;

		public BoundarySlotAssetType BoundaryType;

		public bool SpawnTracks;

		public bool ShowShadows;
	}
}

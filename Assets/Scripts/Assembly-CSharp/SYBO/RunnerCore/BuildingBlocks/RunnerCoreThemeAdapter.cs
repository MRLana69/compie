using System;
using System.Collections.Generic;
using SYBO.Components.Pooling;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[Serializable]
	public class RunnerCoreThemeAdapter
	{
		[Serializable]
		private struct BoundarySlotEntry
		{
			public BoundarySlotAssetType Type;

			public BoundaryAssetSpawnState[] SpawnStates;
		}

		private class BoundaryAssetSpawnState
		{
			public ThemedAsset Prefab;

			public BoundaryAssetConfig Config;

			public int NextSpawn;
		}

		private struct BoundaryAssetCacheEntry
		{
			public BoundarySlotAssetType Slot;

			public BoundaryAssetSpawnState SpawnState;
		}

		public struct BoundaryAssetResult
		{
			public BoundarySlotAssetType Slot;

			public ThemedAsset Prefab;
		}

		private List<BoundarySlotEntry> _boundaryAssets;

		private List<BoundaryAssetCacheEntry> _availableBoundaryAssetCache;

		private Theme _theme;

		public RunnerCoreThemeAdapter(Theme theme)
		{
		}

		public void ResetSpawnStates(SyboRandom random)
		{
		}

		public void SetBlockPreloadAmounts(SpawnPool spawnPool)
		{
		}

		public BoundaryAssetResult GetBoundaryAsset(ChunkBoundarySlot.SideType side, int maxDepth, int currentDistance, SyboRandom random)
		{
			return default;
		}

		public ThemedAsset[] RequestAssets(ThemedAssetType type)
		{
			return null;
		}
	}
}

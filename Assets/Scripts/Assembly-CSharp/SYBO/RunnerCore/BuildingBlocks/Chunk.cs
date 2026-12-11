using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class Chunk : CacheBehavior, IMirrorableCallback
	{
		[Serializable]
		public class ChunkInfo
		{
			public Vector3i ExitAnchorOffset;

			public bool SpawnBoundaryAssets;

			public ChunkBoundarySlot[] BoundarySlots;

			public List<BoundarySlotStreak> BoundaryStreaks;
		}

		public Action<Chunk> OnPrepared;

		public Action<Chunk> OnSpawned;

		public Action<Chunk> OnDespawned;

		public Action<Chunk> OnLogicSpawned;

		public Action<Chunk> OnGraphicsSpawned;

		public Action<Chunk> OnGraphicsSpawnStarted;

		[SerializeField]
		protected ChunkInfo _info;

		[SerializeField]
		protected ChunkBlockRenderer _chunkBlockRenderer;

		public Action NextChunkAssigned;

		private Chunk _next;

		public Chunk Previous { get; set; }

		public Chunk Next
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SyboRandom Random { get; private set; }

		public List<Block> Blocks { get; }

		public List<ChunkRandomizer> Randomizers { get; }

		public List<ChunkAssetPlacer> AssetPlacers { get; }

		public List<Collider> Colliders { get; }

		public float Depth { get; private set; }

		public ChunkInfo Info => null;

		public ChunkBlockRenderer ChunkBlockRenderer => null;

		public Vector3 ExitAnchorWorldPosition => default;

		public RunnerCoreThemeAdapter Theme { get; set; }

		protected virtual void Awake()
		{
		}

		public virtual void Prepare(SyboRandom random)
		{
		}

		public virtual void Spawn()
		{
		}

		public virtual void Despawn()
		{
		}

		public void ToggleColliders()
		{
		}

		public void DisableColliders()
		{
		}

		public void EnableColliders()
		{
		}

		private void ComputeBoundaryStreaksInternal()
		{
		}

		private void ComputeBoundaryStreaksInternal(List<ChunkBoundarySlot> slots)
		{
		}

		private void RegisterBoundaryStreak(List<ChunkBoundarySlot> streak)
		{
		}

		void IMirrorableCallback.MirrorCallback()
		{
		}
	}
}

using System.Collections.Generic;
using SYBO.Components.Pooling;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class ChunkBuilder
	{
		private const float DefaultCleanupDistance = 300f;

		protected Vector3 _nextAnchorPosition;

		protected SpawnPool _chunkPool;

		protected List<Chunk> _chunks;

		public float CleanupDistance { get; set; }

		public Chunk LastChunk => null;

		public Vector3 NextAnchorPosition => default;

		public ChunkBuilder(SpawnPool chunkPool)
		{
		}

		public void Prepare(Vector3 startPosition)
		{
		}

		public void CleanupPassedChunks(float observerPosition)
		{
		}

		public void CleanAllChunks()
		{
		}

		private void DespawnChunk(Chunk chunk)
		{
		}

		public virtual Chunk BeginChunkPlacement(Chunk chunkPrefab)
		{
			return null;
		}

		public virtual Chunk BeginChunkInsertPlacement(Chunk chunkPrefab, float preferredPosition)
		{
			return null;
		}

		public void FinishChunkPlacement()
		{
		}

		public Chunk FindPreviousChunk(Vector3 position)
		{
			return null;
		}

		public Chunk FindNextChunk(Vector3 position)
		{
			return null;
		}

		public Chunk FindCurrentChunk(Vector3 position)
		{
			return null;
		}

		public void WorldReposition(float amount)
		{
		}

		public void PrintSpawnedSections()
		{
		}

		public void PrintSpawnedChunks()
		{
		}
	}
}

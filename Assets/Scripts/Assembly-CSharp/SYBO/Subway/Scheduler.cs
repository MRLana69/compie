using System.Collections.Generic;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class Scheduler : ScriptableObject
	{
		public virtual void Reset()
		{
		}

		public virtual void OnPrepare(SyboRandom random)
		{
		}

		public abstract bool HasQueuedSection();

		public abstract SectionConfig GetNextSection(int distance, SyboRandom random, out float requestedPosition);

		public abstract List<Chunk> GetAllChunkPrefabs();
	}
}

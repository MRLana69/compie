using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class SectionSequentialConfig : SectionConfig
	{
		public class SequentialIterator : ISectionIterator
		{
			public Chunk[] Chunks;

			private int _currentChunkIndex;

			Chunk ISectionIterator.GetNextChunkPrefab(SyboRandom random)
			{
				return null;
			}

			bool ISectionIterator.HasNextChunk()
			{
				return false;
			}

			void ISectionIterator.PrepareSection(SyboRandom random)
			{
			}
		}

		[SerializeField]
		public Chunk[] Chunks;

		[SerializeField]
		private ConstraintPair[] _constraints;

		public override List<Chunk> GetChunkPrefabs()
		{
			return null;
		}

		public override ConstraintPair GetConstraints(SyboRandom random)
		{
			return null;
		}

		public override float GetEstimatedLength()
		{
			return 0f;
		}

		public override ISectionIterator GetIterator()
		{
			return null;
		}
	}
}

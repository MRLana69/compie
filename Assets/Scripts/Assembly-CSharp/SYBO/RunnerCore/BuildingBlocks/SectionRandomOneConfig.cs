using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class SectionRandomOneConfig : SectionConfig
	{
		public class RandomOneIterator : ISectionIterator
		{
			public Chunk[] Chunks;

			private bool _hasReturnedChunk;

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
		protected ConstraintPair[] _constraints;

		public override List<Chunk> GetChunkPrefabs()
		{
			return null;
		}

		public override float GetEstimatedLength()
		{
			return 0f;
		}

		public override ConstraintPair GetConstraints(SyboRandom random)
		{
			return null;
		}

		public override ISectionIterator GetIterator()
		{
			return null;
		}
	}
}

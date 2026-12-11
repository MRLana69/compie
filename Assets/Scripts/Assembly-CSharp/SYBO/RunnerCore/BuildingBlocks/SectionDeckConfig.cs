using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class SectionDeckConfig : SectionConfig
	{
		public class DeckIterator : ISectionIterator
		{
			private enum LayoutState
			{
				Prelude = 0,
				Deck = 1
			}

			public Chunk[] DeckChunks;

			public Chunk PreludeChunk;

			private List<Chunk> _hand;

			private LayoutState _state;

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
		public Chunk PreludeChunk;

		[SerializeField]
		public Chunk[] DeckChunks;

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

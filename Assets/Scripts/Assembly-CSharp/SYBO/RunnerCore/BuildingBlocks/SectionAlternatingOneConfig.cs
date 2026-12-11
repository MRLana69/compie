using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class SectionAlternatingOneConfig : SectionRandomOneConfig
	{
		public class AlternatingOneIterator : ISectionIterator
		{
			public Chunk[] Chunks;

			public SectionAlternatingOneConfig OwningConfig;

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

		private int _nextIndex;

		public override void Reset()
		{
		}

		public override ISectionIterator GetIterator()
		{
			return null;
		}

		public int GetNextIndex(SyboRandom random)
		{
			return 0;
		}
	}
}

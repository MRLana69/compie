using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class SectionCompositeConfig : SectionConfig
	{
		public class CompositeIterator : ISectionIterator
		{
			public string SectionName;

			public SectionConfig[] Sections;

			private int _numReturnedSections;

			private SectionInstance _currentSection;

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
		public SectionConfig[] Sections;

		[SerializeField]
		private ConstraintPair[] _constraints;

		public override void Reset()
		{
		}

		public override List<Chunk> GetChunkPrefabs()
		{
			return null;
		}

		public override ConstraintPair GetConstraints(SyboRandom random)
		{
			return null;
		}

		public override float MaxSize()
		{
			return 0f;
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

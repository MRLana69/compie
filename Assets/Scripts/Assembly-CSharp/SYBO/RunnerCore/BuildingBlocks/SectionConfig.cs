using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public abstract class SectionConfig : ScriptableObject, IConstraintProvider
	{
		protected ConstraintPair _chosenBoundary;

		public virtual void Reset()
		{
		}

		public abstract ISectionIterator GetIterator();

		public abstract List<Chunk> GetChunkPrefabs();

		public abstract float GetEstimatedLength();

		public abstract ConstraintPair GetConstraints(SyboRandom random);

		public virtual float MaxSize()
		{
			return 0f;
		}

		public SectionInstance MakeInstance(SyboRandom random)
		{
			return default;
		}
	}
}

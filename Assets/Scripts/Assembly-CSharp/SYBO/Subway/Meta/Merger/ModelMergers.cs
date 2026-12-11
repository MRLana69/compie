using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta.Merger
{
	public class ModelMergers
	{
		private Dictionary<Type, ModelMerger> _mergers;

		public void Add(Type type, ModelMerger migrator)
		{
		}

		public void Add<T>(ModelMerger migrator)
		{
		}

		public void Merge(ModelBase source, ModelBase otherModel, MergeGameSnapshot gameSnapshot)
		{
		}
	}
}

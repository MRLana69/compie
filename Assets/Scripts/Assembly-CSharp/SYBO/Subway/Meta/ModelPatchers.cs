using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class ModelPatchers
	{
		private Dictionary<Type, ModelPatchGroup> _patchers;

		public void Add(Type type, ModelPatchGroup patcher)
		{
		}

		public void Add<T>(ModelPatchGroup patcher)
		{
		}

		public int GetLatest(Type type)
		{
			return 0;
		}

		public void Patch(ModelBase source)
		{
		}
	}
}

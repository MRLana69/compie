using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class ModelPatchGroup
	{
		private List<ModelPatcher> _patchers;

		public int MaxPatchIndex;

		public ModelPatchGroup Add(ModelPatcher patcher)
		{
			return null;
		}

		public void Patch(ModelBase model)
		{
		}
	}
}

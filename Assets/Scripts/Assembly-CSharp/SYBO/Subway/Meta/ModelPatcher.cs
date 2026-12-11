namespace SYBO.Subway.Meta
{
	public abstract class ModelPatcher
	{
		public abstract void ApplyPatches(ModelBase baseModel);
	}
	public abstract class ModelPatcher<TOutput> : ModelPatcher where TOutput : ModelBase
	{
		protected abstract void ApplyPatchesInner(TOutput model);

		public override void ApplyPatches(ModelBase baseModel)
		{
		}
	}
}

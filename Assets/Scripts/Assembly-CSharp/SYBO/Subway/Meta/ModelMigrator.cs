namespace SYBO.Subway.Meta
{
	public abstract class ModelMigrator
	{
		public abstract ModelBase Migrate(ModelBase baseModel);
	}
	public abstract class ModelMigrator<TBase, TOutput> : ModelMigrator where TBase : ModelBase where TOutput : ModelBase
	{
		protected abstract TOutput MigrateInner(TBase other);

		public override ModelBase Migrate(ModelBase baseModel)
		{
			return null;
		}
	}
}

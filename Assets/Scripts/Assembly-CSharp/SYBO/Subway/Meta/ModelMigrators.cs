using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class ModelMigrators
	{
		private Dictionary<Type, ModelMigrator> _migrators;

		public void Add(Type type, ModelMigrator migrator)
		{
		}

		public void Add<T>(ModelMigrator migrator)
		{
		}

		public ModelBase Migrate(ModelBase baseModel)
		{
			return null;
		}
	}
}

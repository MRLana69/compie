using System;

namespace SYBO.Subway.Meta.Data
{
	public abstract class AbstractRequirementInstance
	{
		private Type _cachedType;

		public abstract bool Validate();

		public Type GetCachedType()
		{
			return null;
		}
	}
}

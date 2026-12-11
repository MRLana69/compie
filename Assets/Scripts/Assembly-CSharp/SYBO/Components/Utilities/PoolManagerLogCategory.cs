using SYBO.Components.Logging;

namespace SYBO.Components.Utilities
{
	public class PoolManagerLogCategory : LogCategory
	{
		public PoolManagerLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}

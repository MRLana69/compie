using SYBO.Components.Logging;

namespace SYBO.Components.Utilities
{
	public class UtilitiesCategory : LogCategory
	{
		public UtilitiesCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}

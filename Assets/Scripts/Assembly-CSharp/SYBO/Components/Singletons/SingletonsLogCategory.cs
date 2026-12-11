using SYBO.Components.Logging;

namespace SYBO.Components.Singletons
{
	public class SingletonsLogCategory : LogCategory
	{
		public SingletonsLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}

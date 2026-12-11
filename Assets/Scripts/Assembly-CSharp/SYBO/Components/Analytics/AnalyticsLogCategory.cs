using SYBO.Components.Logging;

namespace SYBO.Components.Analytics
{
	public class AnalyticsLogCategory : LogCategory
	{
		public AnalyticsLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}

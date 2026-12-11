using SYBO.Components.Logging;

namespace SYBO.Components.BuildSizeMonitor
{
	public class BuildSizeMonitorLogCategory : LogCategory
	{
		public BuildSizeMonitorLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}

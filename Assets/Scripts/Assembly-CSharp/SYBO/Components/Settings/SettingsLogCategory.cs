using SYBO.Components.Logging;

namespace SYBO.Components.Settings
{
	public class SettingsLogCategory : LogCategory
	{
		public SettingsLogCategory(int categoryId)
			: base(0)
		{
		}

		public override string[] GetCallstackPrefixes()
		{
			return null;
		}
	}
}

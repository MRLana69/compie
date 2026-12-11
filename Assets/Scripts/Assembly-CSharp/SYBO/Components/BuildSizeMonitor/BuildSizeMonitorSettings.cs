using SYBO.Components.Settings;

namespace SYBO.Components.BuildSizeMonitor
{
	public class BuildSizeMonitorSettings
	{
		[DebugSetting]
		public string ProjectId;

		[DebugSetting]
		public string BaseLine;

		[DebugSetting]
		public string Server;
	}
}

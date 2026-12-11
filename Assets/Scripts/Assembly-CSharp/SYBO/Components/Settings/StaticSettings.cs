using System;
using SYBO.Components.BuildSizeMonitor;
using SYBO.Components.ComponentsManager;
using SYBO.Components.Logging;

namespace SYBO.Components.Settings
{
	public static class StaticSettings
	{
		[DebugSetting]
		public static BuildSizeMonitorSettings BuildSizeMonitor;

		[DebugSetting]
		public static ComponentsManagerSettings ComponentsManager;

		public static LogSettings Log;

		public static RuntimeSettings Runtime;

		[NonSerialized]
		public static bool active;

		static StaticSettings()
		{
		}
	}
}

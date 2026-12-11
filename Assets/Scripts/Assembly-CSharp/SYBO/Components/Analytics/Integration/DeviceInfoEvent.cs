using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class DeviceInfoEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly string DeviceOS;

		[SerializeField]
		public readonly string DevicePlatformConfig;

		[SerializeField]
		public readonly string Device;

		[SerializeField]
		public readonly string DeviceID;

		[SerializeField]
		public readonly string Language;

		[SerializeField]
		public readonly int PerformanceLevel;

		[SerializeField]
		public readonly int ScreenHeight;

		[SerializeField]
		public readonly int ScreenWidth;

		[SerializeField]
		public readonly int ScreenPPI;

		[SerializeField]
		public readonly string Gpu;

		[SerializeField]
		public readonly int GpuScore;

		[SerializeField]
		public readonly int CpuTreads;

		[SerializeField]
		public readonly int CpuFrequencey;

		[SerializeField]
		public readonly int SystemMemory;

		[SerializeField]
		public readonly string OnlineSettingsLocale;

		public override string EventName => null;

		public DeviceInfo.PerformanceLevel GetPerformanceLevel()
		{
			return DeviceInfo.PerformanceLevel.Low;
		}

		public static string GetTrimmedGPUName()
		{
			return null;
		}
	}
}

using UnityEngine;

namespace SYBO.Components.Analytics
{
	public class DeviceInfoEvent : BaseSessionEvent
	{
		[SerializeField]
		public readonly string DeviceOS;

		[SerializeField]
		public readonly string Device;

		[SerializeField]
		public readonly string DeviceID;

		[SerializeField]
		public readonly string Language;

		[SerializeField]
		public readonly int ScreenHeight;

		[SerializeField]
		public readonly int ScreenWidth;

		[SerializeField]
		public readonly int ScreenPPI;

		[SerializeField]
		public readonly string Gpu;

		[SerializeField]
		public readonly int CpuTreads;

		[SerializeField]
		public readonly int CpuFrequencey;

		[SerializeField]
		public readonly int SystemMemory;

		public override string EventName => null;

		public DeviceInfoEvent()
		{
		}

		protected DeviceInfoEvent(bool initializeParentValues)
		{
		}

		public static string GetDeviceInfoJson()
		{
			return null;
		}

		public static string GetTrimmedGPUName()
		{
			return null;
		}
	}
}

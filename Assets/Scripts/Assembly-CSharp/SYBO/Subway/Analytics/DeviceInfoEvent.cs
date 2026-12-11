namespace SYBO.Subway.Analytics
{
	public class DeviceInfoEvent : AnalyticsDataEvent
	{
		private const string ScreenHeight = "screen_height";

		private const string ScreenWidth = "screen_width";

		private const string ScreenPpi = "screen_ppi";

		private const string Gpu = "gpu";

		private const string GpuAPI = "gpu_api";

		private const string GpuRam = "gpu_ram";

		private const string GpuShaderLevel = "gpu_shader_level";

		private const string GpuMaxTextureSize = "gpu_max_texture_size";

		private const string CpuName = "cpu";

		private const string CpuThreads = "cpu_threads";

		private const string CpuFrequency = "cpu_frequency";

		private const string SystemMemory = "system_memory";

		private const string SupportsInstancing = "device_rating";

		public DeviceInfoEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure()
		{
			return null;
		}

		private string GetTrimmedGPUName()
		{
			return null;
		}
	}
}

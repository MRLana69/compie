using Kiloo.Common.Performance;
using UnityEngine;

public class DeviceInfo
{
	public enum FormFactor
	{
		iPhone = 0,
		iPad = 1,
		small = 2,
		medium = 3,
		large = 4,
		iPhone5 = 5,
		iPhone6 = 6,
		iPhone6Plus = 7,
		iPhoneUnknown = 8
	}

	public enum PerformanceLevel
	{
		Low = 0,
		Medium = 1,
		High = 2
	}

	public enum MobileDeviceType
	{
		Tablet = 0,
		Phone = 1
	}

	private const int DEFAULT_ANDROID_PERFORMANCE_LEVEL_THRESHOLD_VALUE = 1000;

	private const int DEFAULT_KINDLE_PERFORMANCE_LEVEL_THRESHOLD_VALUE = 900;

	private static readonly string ShaderBackgroundBlendSrcPropName;

	private static readonly string ShaderBackgroundBlendDstPropName;

	public PerformanceLevel _performanceLevel;

	public string deviceModel;

	private static DeviceInfo _instance;

	public PerformanceLevel performanceLevel => PerformanceLevel.Low;

	public float dpi { get; private set; }

	public FormFactor formFactor { get; private set; }

	public bool isHighres { get; private set; }

	public int gpuScore { get; private set; }

	public GPUCategory gpuCategory { get; private set; }

	public static DeviceInfo Instance => null;

	private DeviceInfo()
	{
	}

	private bool isTabletFormFactor()
	{
		return false;
	}

	public bool IsTablet()
	{
		return false;
	}

	public MobileDeviceType GetMobileDeviceType()
	{
		return MobileDeviceType.Tablet;
	}

	private void SetDeviceInfoForUnknownIphone()
	{
	}

	private void SetDeviceInfoForUnknownIpad()
	{
	}

	private void LogUnknownGPU(string gpuName)
	{
	}

	public bool IsDeviceCapablePerformance(PerformanceLevel perfLevel)
	{
		return false;
	}

	private static void LogError(string msg, Object context = null)
	{
	}

	private static void LogWarning(string msg, Object context = null)
	{
	}

	private static void Log(string msg, Object context = null)
	{
	}
}

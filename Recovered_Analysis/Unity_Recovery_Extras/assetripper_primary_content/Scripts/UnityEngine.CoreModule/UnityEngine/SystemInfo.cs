using System;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine;

public sealed class SystemInfo
{
	public static string operatingSystem => null;

	public static OperatingSystemFamily operatingSystemFamily => OperatingSystemFamily.Other;

	public static string processorType => null;

	public static int processorFrequency => 0;

	public static int processorCount => 0;

	public static int systemMemorySize => 0;

	public static string deviceUniqueIdentifier => null;

	public static string deviceName => null;

	public static string deviceModel => null;

	public static DeviceType deviceType => DeviceType.Unknown;

	public static int graphicsMemorySize => 0;

	public static string graphicsDeviceName => null;

	public static string graphicsDeviceVendor => null;

	public static int graphicsDeviceID => 0;

	public static int graphicsDeviceVendorID => 0;

	public static GraphicsDeviceType graphicsDeviceType => GraphicsDeviceType.OpenGL2;

	public static string graphicsDeviceVersion => null;

	public static int graphicsShaderLevel => 0;

	public static CopyTextureSupport copyTextureSupport => CopyTextureSupport.None;

	public static bool supportsInstancing => false;

	public static int supportedRenderTargetCount => 0;

	public static int maxTextureSize => 0;

	private static bool IsValidEnumValue(Enum value)
	{
		return false;
	}

	public static bool SupportsTextureFormat(TextureFormat format)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetOperatingSystem()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static OperatingSystemFamily GetOperatingSystemFamily()
	{
		return OperatingSystemFamily.Other;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetProcessorType()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetProcessorFrequencyMHz()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetProcessorCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetPhysicalMemoryMB()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetDeviceUniqueIdentifier()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetDeviceName()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetDeviceModel()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static DeviceType GetDeviceType()
	{
		return DeviceType.Unknown;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGraphicsMemorySize()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetGraphicsDeviceName()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetGraphicsDeviceVendor()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGraphicsDeviceID()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGraphicsDeviceVendorID()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static GraphicsDeviceType GetGraphicsDeviceType()
	{
		return GraphicsDeviceType.OpenGL2;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static string GetGraphicsDeviceVersion()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetGraphicsShaderLevel()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static CopyTextureSupport GetCopyTextureSupport()
	{
		return CopyTextureSupport.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool SupportsInstancing()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int SupportedRenderTargetCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool SupportsTextureFormatNative(TextureFormat format)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetMaxTextureSize()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage)
	{
		return GraphicsFormat.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format)
	{
		return GraphicsFormat.None;
	}
}

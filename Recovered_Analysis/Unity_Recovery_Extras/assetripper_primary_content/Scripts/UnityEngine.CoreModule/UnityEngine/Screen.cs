using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class Screen
{
	public static int width
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public static int height
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public static float dpi => 0f;

	public static ScreenOrientation orientation => ScreenOrientation.Unknown;

	[UnityEngine.Bindings.NativeProperty]
	public static int sleepTimeout
	{
		set
		{
		}
	}

	public static Resolution currentResolution => default;

	public static FullScreenMode fullScreenMode => FullScreenMode.ExclusiveFullScreen;

	public static Rect safeArea => default;

	private static ScreenOrientation GetScreenOrientation()
	{
		return ScreenOrientation.Unknown;
	}

	[SpecialName]
	private static void get_currentResolution_Injected(out Resolution ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_safeArea_Injected(out Rect ret)
	{
		ret = default;
	}
}

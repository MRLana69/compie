using System;
using Unity.Collections;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.GlobalIllumination;

public static class Lightmapping
{
	public delegate void RequestLightsDelegate(Light[] requests, NativeArray<LightDataGI> lightsOutput);

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static readonly RequestLightsDelegate s_DefaultDelegate;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static RequestLightsDelegate s_RequestLightsDelegate;

	[UnityEngine.Scripting.RequiredByNativeCode]
	public static void SetDelegate(RequestLightsDelegate del)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public static RequestLightsDelegate GetDelegate()
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	public static void ResetDelegate()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void RequestLights(Light[] lights, IntPtr outLightsPtr, int outLightsCount)
	{
	}
}

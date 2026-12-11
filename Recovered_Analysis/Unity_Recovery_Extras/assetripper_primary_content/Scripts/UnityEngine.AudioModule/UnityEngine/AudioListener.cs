using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class AudioListener : AudioBehaviour
{
	[UnityEngine.Bindings.NativeThrows]
	private static void GetOutputDataHelper([Out] float[] samples, int channel)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private static void GetSpectrumDataHelper([Out] float[] samples, int channel, FFTWindow window)
	{
	}

	public static void GetOutputData(float[] samples, int channel)
	{
	}

	public static void GetSpectrumData(float[] samples, int channel, FFTWindow window)
	{
	}
}

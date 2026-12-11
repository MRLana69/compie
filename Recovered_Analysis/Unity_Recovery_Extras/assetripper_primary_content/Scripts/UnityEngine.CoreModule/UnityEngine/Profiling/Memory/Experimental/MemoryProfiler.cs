using System;
using System.Runtime.CompilerServices;
using UnityEngine.Profiling.Experimental;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling.Memory.Experimental;

public sealed class MemoryProfiler
{
	[CompilerGenerated]
	private static Action<string, bool> m_SnapshotFinished;

	[CompilerGenerated]
	private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk;

	[CompilerGenerated]
	private static Action<MetaData> createMetaData;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static byte[] PrepareMetadata()
	{
		return null;
	}

	internal static int WriteIntToByteArray(byte[] array, int offset, int value)
	{
		return 0;
	}

	internal static int WriteStringToByteArray(byte[] array, int offset, string value)
	{
		return 0;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void FinalizeSnapshot(string path, bool result)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void SaveScreenshotToDisk(string path, bool result, IntPtr pixelsPtr, int pixelsCount, TextureFormat format, int width, int height)
	{
	}
}

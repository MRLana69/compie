using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class AudioClip : Object
{
	public delegate void PCMReaderCallback(float[] data);

	public delegate void PCMSetPositionCallback(int position);

	[CompilerGenerated]
	private PCMReaderCallback m_m_PCMReaderCallback;

	[CompilerGenerated]
	private PCMSetPositionCallback m_m_PCMSetPositionCallback;

	[UnityEngine.Bindings.NativeProperty]
	public float length => 0f;

	[UnityEngine.Bindings.NativeProperty]
	public int samples => 0;

	[UnityEngine.Bindings.NativeProperty]
	public int channels => 0;

	public int frequency => 0;

	[Obsolete]
	public bool isReadyToPlay => false;

	public AudioClipLoadType loadType => AudioClipLoadType.DecompressOnLoad;

	public bool preloadAudioData => false;

	public bool ambisonic => false;

	public bool loadInBackground => false;

	public AudioDataLoadState loadState
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return AudioDataLoadState.Unloaded;
		}
	}

	private event PCMReaderCallback m_PCMReaderCallback
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private event PCMSetPositionCallback m_PCMSetPositionCallback
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private AudioClip()
	{
	}

	private static bool GetData(AudioClip clip, [Out] float[] data, int numSamples, int samplesOffset)
	{
		return false;
	}

	private static bool SetData(AudioClip clip, float[] data, int numsamples, int samplesOffset)
	{
		return false;
	}

	private static AudioClip Construct_Internal()
	{
		return null;
	}

	private string GetName()
	{
		return null;
	}

	private void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream)
	{
	}

	public bool LoadAudioData()
	{
		return false;
	}

	public bool UnloadAudioData()
	{
		return false;
	}

	public bool GetData(float[] data, int offsetSamples)
	{
		return false;
	}

	public bool SetData(float[] data, int offsetSamples)
	{
		return false;
	}

	[Obsolete]
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream)
	{
		return null;
	}

	[Obsolete]
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback)
	{
		return null;
	}

	[Obsolete]
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback)
	{
		return null;
	}

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream)
	{
		return null;
	}

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback)
	{
		return null;
	}

	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback)
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void InvokePCMReaderCallback_Internal(float[] data)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void InvokePCMSetPositionCallback_Internal(int position)
	{
	}
}

using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Audio;

[UnityEngine.Bindings.NativeType]
public class AudioSampleProvider
{
	public delegate void SampleFramesHandler(AudioSampleProvider provider, uint sampleFrameCount);

	[CompilerGenerated]
	private SampleFramesHandler sampleFramesAvailable;

	[CompilerGenerated]
	private SampleFramesHandler sampleFramesOverflow;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void InvokeSampleFramesAvailable(int sampleFrameCount)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void InvokeSampleFramesOverflow(int droppedSampleFrameCount)
	{
	}
}

using UnityEngine.Bindings;

namespace UnityEngine.Audio;

public class AudioMixerSnapshot : Object
{
	[UnityEngine.Bindings.NativeProperty]
	public AudioMixer audioMixer => null;

	internal AudioMixerSnapshot()
	{
	}
}

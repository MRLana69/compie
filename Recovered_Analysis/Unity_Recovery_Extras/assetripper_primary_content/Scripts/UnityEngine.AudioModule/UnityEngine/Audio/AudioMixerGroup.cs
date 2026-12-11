using UnityEngine.Bindings;

namespace UnityEngine.Audio;

public class AudioMixerGroup : Object
{
	[UnityEngine.Bindings.NativeProperty]
	public AudioMixer audioMixer => null;

	internal AudioMixerGroup()
	{
	}
}

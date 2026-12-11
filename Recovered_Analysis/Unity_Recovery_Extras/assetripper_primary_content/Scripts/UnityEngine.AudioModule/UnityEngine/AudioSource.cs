using UnityEngine.Audio;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine;

public sealed class AudioSource : AudioBehaviour
{
	public float volume
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float pitch
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public AudioClip clip
	{
		set
		{
		}
	}

	public AudioMixerGroup outputAudioMixerGroup
	{
		set
		{
		}
	}

	public bool isPlaying => false;

	public bool loop
	{
		set
		{
		}
	}

	public bool playOnAwake
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public float spatialBlend
	{
		set
		{
		}
	}

	public bool mute
	{
		set
		{
		}
	}

	public float minDistance
	{
		set
		{
		}
	}

	public float maxDistance
	{
		set
		{
		}
	}

	public AudioRolloffMode rolloffMode
	{
		set
		{
		}
	}

	private static float GetPitch(AudioSource source)
	{
		return 0f;
	}

	private static void SetPitch(AudioSource source, float pitch)
	{
	}

	private static void PlayHelper(AudioSource source, ulong delay)
	{
	}

	private void Stop(bool stopOneShots)
	{
	}

	[ExcludeFromDocs]
	public void Play()
	{
	}

	public void Stop()
	{
	}
}

using UnityEngine.Bindings;

namespace UnityEngine.Audio;

[ExcludeFromPreset]
[ExcludeFromObjectFactory]
public class AudioMixer : Object
{
	[UnityEngine.Bindings.NativeProperty]
	public AudioMixerGroup outputAudioMixerGroup
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public AudioMixerUpdateMode updateMode
	{
		get
		{
			return AudioMixerUpdateMode.Normal;
		}
		set
		{
		}
	}

	internal AudioMixer()
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public AudioMixerSnapshot FindSnapshot(string name)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	public AudioMixerGroup[] FindMatchingGroups(string subPath)
	{
		return null;
	}

	internal void TransitionToSnapshot(AudioMixerSnapshot snapshot, float timeToReach)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private void TransitionToSnapshotInternal(AudioMixerSnapshot snapshot, float timeToReach)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public void TransitionToSnapshots(AudioMixerSnapshot[] snapshots, float[] weights, float timeToReach)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public bool SetFloat(string name, float value)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	public bool ClearFloat(string name)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	public bool GetFloat(string name, out float value)
	{
		value = default;
		return false;
	}
}

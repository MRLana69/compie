using System.Collections;
using UnityEngine;

public class Sound
{
	private So _manager;

	private GameObject gameObject;

	private bool _isAvailable;

	public AudioSource audioSource;

	public bool destroyAfterPlay;

	private string _name;

	public bool IsAvailable => false;

	public string name => null;

	public bool loop
	{
		set
		{
		}
	}

	public Sound(So manager)
	{
	}

	public void destroySelf()
	{
	}

	public void Stop()
	{
	}

	public void Pause()
	{
	}

	public void Rewind()
	{
	}

	public IEnumerator fadeOutAndStop(float duration)
	{
		return null;
	}

	public IEnumerator playAudioClip(AudioClip audioClip, AudioRolloffMode rolloff, float minVolume, float maxVolume, float minPitch, float maxPitch, Vector3 position, bool willLoop = false)
	{
		return null;
	}

	public IEnumerator play(AudioRolloffMode rolloff, float minVolume, float maxVolume, float minPitch, float maxPitch, Vector3 position, bool willLoop)
	{
		return null;
	}
}

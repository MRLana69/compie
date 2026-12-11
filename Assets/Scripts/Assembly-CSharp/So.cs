using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class So : MonoBehaviour
{
	public static So Instance;

	public int initialCapacity;

	public int maxCapacity;

	private List<Sound> _soundList;

	private Sound _bgSound;

	private bool _audioWasPlaying;

	private float _audioTime;

	private void Awake()
	{
	}

	private void OnApplicationPause(bool didPause)
	{
	}

	private void OnSfxSettingsChanged()
	{
	}

	public void playBGMusic(AudioClip audioClip, float volume, bool loop)
	{
	}

	private void MuteAllSfx()
	{
	}

	public void beginPlaySound(AudioClipInfo audioClip)
	{
	}

	private IEnumerator playSoundAsync(AudioClipInfo audioClip)
	{
		return null;
	}

	public Sound playSound(AudioClipInfo audioClip, bool willLoop = false)
	{
		return null;
	}

	public Sound playSound(AudioClipInfo audioClipInfo, float hardVolume, float hardPitch)
	{
		return null;
	}

	public Sound playSound(AudioClipInfo audioClipInfo, float hardVolume, float hardPitch, bool willLoop = false)
	{
		return null;
	}

	public Sound playSound(AudioClip audioClip, AudioRolloffMode rolloff, float volume, Vector3 position)
	{
		return null;
	}

	public Sound playSound(AudioClip audioClip, AudioRolloffMode rolloff, float minVolume, float maxVolume, float minPitch, float maxPitch, Vector3 position, bool willLoop = false)
	{
		return null;
	}

	public void removeSound(Sound s)
	{
	}
}

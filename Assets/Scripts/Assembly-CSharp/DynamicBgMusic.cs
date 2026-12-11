using System.Collections;
using UnityEngine;

public class DynamicBgMusic : MonoBehaviour
{
	public AudioClip[] audioClips;

	public AudioClip masterClip;

	private AudioSource masterSource;

	private AudioSource[] audioSources;

	public float minFadeTime;

	public float maxFadeTime;

	public float minPlayingTime;

	public float maxPlayingTime;

	public float minPauseTime;

	public float maxPauseTime;

	public float minPlayingVolume;

	public float maxPlayingVolume;

	public float masterSourceVolume;

	private void Awake()
	{
	}

	private AudioClip FindNotYetPlayingLoop()
	{
		return null;
	}

	private IEnumerator LoopFader(int audioSourceID)
	{
		return null;
	}
}

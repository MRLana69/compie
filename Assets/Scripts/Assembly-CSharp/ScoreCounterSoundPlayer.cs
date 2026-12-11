using System.Collections;
using UnityEngine;

public class ScoreCounterSoundPlayer : MonoBehaviour
{
	public AudioClip scoreSound;

	public float volume;

	public float stepDelay;

	private float count;

	private AudioSource scoreSource;

	private bool playScore;

	private void Awake()
	{
	}

	public void PlayCoinSound(float countFactor)
	{
	}

	private IEnumerator ScoreSoundTimer()
	{
		return null;
	}

	public void StopScoreSound()
	{
	}
}

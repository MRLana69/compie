using System.Collections;
using UnityEngine;

public class TurnTableLoopPlayer : MonoBehaviour
{
	private AudioSource audioSource;

	private AudioSource rewardSource;

	public AudioLoopInfo audioLoopInfo;

	public AudioClipInfo audioRewardInfo;

	private Coroutine startRoutine;

	private void Awake()
	{
	}

	public void StartLoop()
	{
	}

	public void StopLoop()
	{
	}

	private IEnumerator StartLooper(AudioLoopInfo audioLoopInfo)
	{
		return null;
	}

	private IEnumerator StopLooper(AudioLoopInfo audioLoopInfo)
	{
		return null;
	}
}

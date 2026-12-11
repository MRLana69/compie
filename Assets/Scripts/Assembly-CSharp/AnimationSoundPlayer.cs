using System.Collections.Generic;
using UnityEngine;

public class AnimationSoundPlayer : MonoBehaviour
{
	public Animation TargetAnimation;

	public List<KeyFrameAudio> AudioClips;

	private static List<string> nodesInitialized;

	private int nextAudioClipIndex;

	private List<KeyFrameAudio> AudioClipsInitialized;

	private void Start()
	{
	}

	public void Add(KeyFrameAudio key)
	{
	}

	public virtual void PlayKeyframeAnimation(int soundIndex)
	{
	}
}

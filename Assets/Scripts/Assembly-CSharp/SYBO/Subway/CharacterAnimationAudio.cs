using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterAnimationAudio : AudioHandler
	{
		public enum AnimationCallback
		{
			PlayKeyframeAnimation = 0,
			PlayJump = 1
		}

		[SerializeField]
		private List<KeyFrameAudioEventObject> _keyFrameAudioEventObjects;

		[Space]
		[SerializeField]
		private string[] _excludedClips;

		[SerializeField]
		private CharacterAnimationConfig _animationConfig;

		[SerializeField]
		private AudioClipInfo _superJumpAudio;

		private int _nextAudioClipIndex;

		private List<KeyFrameInfo> _audioClipsInitialized;

		private Animator _targetAnimator;

		private CharacterGraphics _characterGraphics;

		private void Awake()
		{
		}

		private void HandleAnimatorControllerChanged(RuntimeAnimatorController obj)
		{
		}

		public void AddAudioEventsToAnimationClips()
		{
		}

		public void AddEventToAnimationClip(KeyFrameAudioEventObject key, AnimationClip clip)
		{
		}

		public void PlayKeyframeAnimation(int soundIndex)
		{
		}

		public void PlayJump(int soundIndex)
		{
		}

		private bool ShouldMute(KeyFrameInfo info)
		{
			return false;
		}
	}
}

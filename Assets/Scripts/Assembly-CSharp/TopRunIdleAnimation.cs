using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TopRunIdleAnimation : MonoBehaviour
{
	[Serializable]
	public class AnimationElement
	{
		public AnimationClip clip;

		public int propability;
	}

	[Serializable]
	public class TopRunAnimationSettings
	{
		public string name;

		public AnimationClip topRunStart;

		public List<AnimationClip> topRunIdles;

		public List<AnimationClip> topRunHandMiss;

		public List<AnimationElement> topRunHandHit;
	}

	public delegate void AnimationFinishDelegate();

	private Animation Target;

	public bool PlayIdleAnimations;

	public bool paused;

	private IEnumerator animationRoutine;

	private float nextAnimationTime;

	public TopRunAnimationSettings[] animationSettings;

	private List<AnimationClip> topRunHandHitWeighted;

	private Dictionary<string, TopRunAnimationSettings> _characterToAnimationSettings;

	[CompilerGenerated]
	private AnimationFinishDelegate m_AnimationFinished;

	public event AnimationFinishDelegate AnimationFinished
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private Animation FindAnimationInParent(GameObject current)
	{
		return null;
	}

	private void Update()
	{
	}

	public void TR_ActivateIdle()
	{
	}

	public void TR_PlayMiss()
	{
	}

	public void TR_PlayHit()
	{
	}

	private TopRunAnimationSettings GetAnnimationSettingsFor(string name)
	{
		return null;
	}

	private IEnumerator PlayTRIdles()
	{
		return null;
	}

	private IEnumerator PlayTRmiss()
	{
		return null;
	}

	private IEnumerator PlayTRhit()
	{
		return null;
	}
}

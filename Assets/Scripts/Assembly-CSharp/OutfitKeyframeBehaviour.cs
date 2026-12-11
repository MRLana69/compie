using System.Collections.Generic;
using UnityEngine;

public class OutfitKeyframeBehaviour : MonoBehaviour
{
	private bool _initialized;

	private Animation _targetAnimation;

	public ParticleSystem[] TargetObjects;

	public List<KeyFrameAction> Actions;

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	private void Initialize()
	{
	}

	private Animation GetAnimationInAncestors(Transform transform)
	{
		return null;
	}

	private void DoKeyframeAnimation(int soundIndex)
	{
	}
}

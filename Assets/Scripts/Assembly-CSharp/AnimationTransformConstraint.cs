using System;
using UnityEngine;

public class AnimationTransformConstraint : MonoBehaviour
{
	[Serializable]
	private class ConstraintRange
	{
		public int StartKeyframe;

		public int EndKeyframe;
	}

	[SerializeField]
	private string _animationName;

	[SerializeField]
	private ConstraintRange _range;

	[SerializeField]
	private string _targetTransformName;

	private Animation _animation;

	private Transform _targetTransform;

	private void Start()
	{
	}

	private Animation FindAnimationInParent(Transform current)
	{
		return null;
	}

	private void LateUpdate()
	{
	}
}

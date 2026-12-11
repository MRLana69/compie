using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class ConstrainedAnimationSelector : BaseAnimatorRandomizer
	{
		[SerializeField]
		private AnimationClip[] _animations;

		[SerializeField]
		private string _state;

		[SerializeField]
		private UnityEvent _onAnimationSelected;

		[SerializeField]
		private bool _defaultToFirst;

		private List<AnimationConstraint> _constraints;

		public string State => null;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public void UpdateAnimationConstraints(IAnimationConstraintProvider animationConstraintProvider)
		{
		}

		public override void Reset(Animator animator)
		{
		}

		protected override int GetRandomAnimation(SyboRandom syboRandom)
		{
			return 0;
		}
	}
}

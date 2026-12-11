using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class HoverboardAnimationData : ScriptableObject
	{
		[SerializeField]
		private List<AnimatorStateConstraints> _stateAnimations;

		public List<AnimatorStateConstraints> States
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void UpdateAnimationConstraints(ConstrainedAnimationSelector[] selectors)
		{
		}

		public void UpdateAnimationConstraints(ConstrainedAnimationSelector selector)
		{
		}

		private AnimatorStateConstraints GetAnimationsForState(string state)
		{
			return null;
		}

		public void RemoveState(string state)
		{
		}
	}
}

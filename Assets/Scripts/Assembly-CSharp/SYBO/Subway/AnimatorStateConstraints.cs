using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class AnimatorStateConstraints : IAnimationConstraintProvider
	{
		[SerializeField]
		private string _state;

		[SerializeField]
		private List<string> _animations;

		[SerializeField]
		private List<AnimationConstraint> _constraints;

		public string State
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<string> Animations
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<AnimationConstraint> Constraints
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}

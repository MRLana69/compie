using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class AnimationOverrideSet
	{
		[SerializeField]
		private AnimationOverrideMode _overrideMode;

		[SerializeField]
		private AnimatorOverrideController _overrideController;

		[SerializeField]
		private int _layerIndex;

		private SmoothLayerWeightSetter _layerSetter;

		public void ApplyOverride(Animator animator, RuntimeAnimatorController defaultController)
		{
		}

		public void RemoveOverride(Animator animator, RuntimeAnimatorController defaultController)
		{
		}

		public bool IsApplied(Animator animator)
		{
			return false;
		}

		private void SetAnimatorController(Animator animator, RuntimeAnimatorController animatorController)
		{
		}
	}
}

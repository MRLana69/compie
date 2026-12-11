using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseAnimatorRandomizer : StateMachineBehaviour
	{
		[SerializeField]
		protected string _selectionParameter;

		private SyboRandom _random;

		protected virtual void SetParameter(Animator animator)
		{
		}

		public virtual void Reset(Animator animator)
		{
		}

		protected int GetRandomAnimation()
		{
			return 0;
		}

		protected abstract int GetRandomAnimation(SyboRandom syboRandom);

		protected bool IsLayerActive(Animator animator, int layerIndex)
		{
			return false;
		}

		private AnimatorControllerParameterType GetParameterType(Animator animator, string parameter)
		{
			return (AnimatorControllerParameterType)0;
		}
	}
}

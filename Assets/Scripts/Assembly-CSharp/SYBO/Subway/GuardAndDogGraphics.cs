using System.Collections;
using UnityEngine;

namespace SYBO.Subway
{
	public class GuardAndDogGraphics : MonoBehaviour
	{
		[SerializeField]
		private Animator _guardAnimator;

		[SerializeField]
		private Animator _dogAnimator;

		[SerializeField]
		private RuntimeAnimatorController _defaultGuardAnimatorController;

		[SerializeField]
		private RuntimeAnimatorController _defaultDogAnimatorController;

		[SerializeField]
		private SkinnedMeshRenderer _guardRenderer;

		[SerializeField]
		private SkinnedMeshRenderer _dogRenderer;

		[SerializeField]
		private bool _debug;

		public Transform GuardTransform => null;

		public Transform DogTransform => null;

		public bool IsVisible { get; private set; }

		public void SetVisible(bool visible)
		{
		}

		public void SetVisuals(ThemeConfig themeConfig)
		{
		}

		private void SetAnimatorOverride(Animator animator, RuntimeAnimatorController defaultController, RuntimeAnimatorController controllerOverride)
		{
		}

		public void SetTrigger(int animationTrigger)
		{
		}

		public void SetBool(int animationParam, bool value)
		{
		}

		public void SetTriggersDelayed(int animationTrigger, float dogDelay, float guardDelay)
		{
		}

		private IEnumerator SetTriggerDelayed(Animator animator, int trigger, float delay)
		{
			return null;
		}
	}
}

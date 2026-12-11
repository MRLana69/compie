using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInSpinner : UISlideIn
	{
		[SerializeField]
		private UILabel _messageLabel;

		[SerializeField]
		private UISprite _spinner;

		private Transform _cachedSpinnerTransform;

		private readonly Vector3 _singleStepRotation;

		private const float SINGLE_STEP_THRESHOLD = 0.1f;

		private int _currentStep;

		private float _currentDuration;

		private const int STEP_COUNT = 8;

		private void SetupSlidein(string message)
		{
		}

		private void Update()
		{
		}
	}
}

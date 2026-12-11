using UnityEngine;

namespace UI
{
	public class TutorialIconAnimation : MonoBehaviour
	{
		public enum AnimationState
		{
			None = 0,
			Scaling = 1,
			Blinking = 2,
			Waiting = 3
		}

		private const float SCALE_DURATION = 1f;

		private const float WAIT_DURATION = 2f;

		private const float BLINK_DURATION = 1f;

		private readonly Vector3 _startScale;

		private readonly Vector3 _endScale;

		[SerializeField]
		private UISprite _mainIcon;

		[SerializeField]
		private UISprite _blinkIcon;

		private string _id;

		private AnimationState _animationState;

		private float _currentAnimationTime;

		public void InitAnimation(string id)
		{
		}

		public void ShowIcon(bool show)
		{
		}

		public void SetAnimationState(AnimationState state)
		{
		}

		private void Update()
		{
		}
	}
}

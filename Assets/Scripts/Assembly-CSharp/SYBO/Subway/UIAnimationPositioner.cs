using UnityEngine;

namespace SYBO.Subway
{
	public class UIAnimationPositioner : MonoBehaviour
	{
		[SerializeField]
		private float _moveStartTime;

		[SerializeField]
		private float _moveEndTime;

		[SerializeField]
		private AnimationCurve _xAnimation;

		[SerializeField]
		private AnimationCurve _yAnimation;

		[SerializeField]
		private float _startScreenX;

		[SerializeField]
		private float _startScreenY;

		[SerializeField]
		private RectTransform _endRect;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private bool _debug;

		private UIAnimation _uiAnimation;

		private float _animationLength;

		private float _elapsedTime;

		private bool _animating;

		private bool _moving;

		private Vector3 _endPosition;

		private Vector3 _startPosition;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void HandleAnimationTriggered()
		{
		}

		private void HandleAnimationStopped()
		{
		}

		private void Update()
		{
		}
	}
}

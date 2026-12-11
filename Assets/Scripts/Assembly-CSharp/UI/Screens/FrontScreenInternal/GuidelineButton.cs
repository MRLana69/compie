using JetBrains.Annotations;
using UnityEngine;

namespace UI.Screens.FrontScreenInternal
{
	public class GuidelineButton : MonoBehaviour
	{
		public enum GuidelineButtonType
		{
			NotSet = 0,
			Hoverboard = 1,
			FacebookOrCollect = 2,
			Mission1 = 3,
			PlayerMenuIntroduction = 4,
			ShopMenuIntroduction = 5
		}

		private enum AnimationState
		{
			None = 0,
			Scaling = 1,
			Blinking = 2,
			Waiting = 3
		}

		[SerializeField]
		private UISprite _infoSprite;

		[SerializeField]
		private UISprite _infoSpriteOverlay;

		[SerializeField]
		private GameObject _breadcrumb;

		[SerializeField]
		private GameObject _discount;

		private bool _showIcon;

		public GuidelineButtonType guidelineButtonType;

		private bool _hasInited;

		private const float SCALE_DURATION = 1f;

		private const float WAIT_DURATION = 2f;

		private const float BLINK_DURATION = 1f;

		private readonly Vector3 _startScale;

		private readonly Vector3 _endScale;

		private AnimationState _animationState;

		private float _currentAnimationTime;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void DetermineVisibility()
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}

		public bool ShouldInfoIconShow()
		{
			return false;
		}

		private void ForceAnimation()
		{
		}

		private void EnableInfoIcon()
		{
		}

		private void InitAnimation()
		{
		}

		private void Update()
		{
		}
	}
}

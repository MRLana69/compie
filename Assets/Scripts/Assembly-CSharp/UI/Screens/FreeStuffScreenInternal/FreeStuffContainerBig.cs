using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UI.FreeStuff;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens.FreeStuffScreenInternal
{
	public class FreeStuffContainerBig : MonoBehaviour
	{
		private enum ButtonState
		{
			Loading = 0,
			NoVideo = 1,
			VideoReady = 2
		}

		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private UISprite _outlineSprite;

		[SerializeField]
		private UISprite _glowSprite;

		[SerializeField]
		private UISprite _iconSprite;

		[SerializeField]
		private GameObject _dinoTexture;

		[SerializeField]
		private UIWidget _iconWidget;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private HorizontalLayout _buttonLayout;

		[SerializeField]
		private GameObject _facebookIcon;

		[SerializeField]
		private GameObject _tvIconWidget;

		[SerializeField]
		private GameObject _loadingSpinner;

		[SerializeField]
		private GameObject _noConnectionSprite;

		[SerializeField]
		private GameObject _coinSprites;

		[SerializeField]
		private UIButtonOverlayOff _buttonOverlayOff;

		[SerializeField]
		private List<GameObject> _starPosition;

		[SerializeField]
		private GameObject _glintStarPrefab;

		[SerializeField]
		private float _starAnimationPause;

		[SerializeField]
		private float _starCountDown;

		[SerializeField]
		private RenderTextureObject _starObject;

		[SerializeField]
		private UITexture _starTexture;

		[SerializeField]
		private Animator _tvAnimator;

		private List<GameObject> _stars;

		private bool _runAnimations;

		private BigFreeStuffContainerPayload _payload;

		private RewardForVideoButtonController _videoHandler;

		private ButtonState _buttonState;

		private const int ICON_WIDGET_SIZE_SMALL = 65;

		private const int ICON_WIDGET_SIZE_BIG = 85;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void SetupIconStars()
		{
		}

		public void Setup(BigFreeStuffContainerPayload payload)
		{
		}

		private void AlignText()
		{
		}

		private void SetupContainer()
		{
		}

		private void AddColors()
		{
		}

		private void AddText()
		{
		}

		private void SetupStars()
		{
		}

		[UsedImplicitly]
		public void OnButtonClick()
		{
		}

		private void SetActiveState()
		{
		}

		private void SetLoadingState()
		{
		}

		private void SetInactiveState()
		{
		}

		public void RefreshVideoLogo()
		{
		}

		private void SetButtonState(ButtonState state)
		{
		}

		private IEnumerator ActivateStars()
		{
			return null;
		}
	}
}

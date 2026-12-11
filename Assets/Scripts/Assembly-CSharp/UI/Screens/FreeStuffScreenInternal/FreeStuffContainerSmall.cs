using JetBrains.Annotations;
using UI.FreeStuff;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens.FreeStuffScreenInternal
{
	public class FreeStuffContainerSmall : MonoBehaviour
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
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private HorizontalLayout _buttonLayout;

		[SerializeField]
		private GameObject _tvIconWidget;

		[SerializeField]
		private GameObject _loadingSpinner;

		[SerializeField]
		private GameObject _noConnectionSprite;

		[SerializeField]
		private UIButtonOverlayOff _buttonOverlayOff;

		[SerializeField]
		private RenderTextureObject _starObject;

		[SerializeField]
		private UITexture _starTexture;

		[SerializeField]
		private Animator _tvAnimator;

		private SmallFreeStuffContainerPayload _payload;

		private RewardForVideoButtonController _videoHandler;

		private ButtonState _buttonState;

		public void Setup(SmallFreeStuffContainerPayload payload)
		{
		}

		private void AlignText()
		{
		}

		private void OnDestroy()
		{
		}

		private void SetupContainer()
		{
		}

		private void AddColors()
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
	}
}

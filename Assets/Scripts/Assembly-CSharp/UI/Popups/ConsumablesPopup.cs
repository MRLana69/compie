using System.Collections;
using Info;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UI.Popups.ConsumablesPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class ConsumablesPopup : UIPopup
	{
		private enum VideoButtonTrackingState
		{
			NotSet = 0,
			NoFill = 1,
			Fill = 2,
			Cooldown = 3
		}

		[SerializeField]
		private UIWidget _bgFill;

		[SerializeField]
		private UILabel _consumableTitle;

		[SerializeField]
		private UILabel _consumableCount;

		[SerializeField]
		private UILabel _consumablePrice;

		[SerializeField]
		private UILabel _consumableDescription;

		[SerializeField]
		private UISprite _glowSprite;

		[SerializeField]
		private UIRect _contentPanel;

		[SerializeField]
		private UIWidget _modelGuideWidget;

		[SerializeField]
		private UISprite _effectBG;

		[SerializeField]
		private GameObject _hoverboardPrefab;

		[SerializeField]
		private GameObject _headstartPrefab;

		[SerializeField]
		private GameObject _scoreboosterPrefab;

		[SerializeField]
		private AnimationCurve _animCurve;

		[SerializeField]
		private float _animationTime;

		[SerializeField]
		private float _modelAnimScaling;

		[SerializeField]
		private float _glowAnimScaling;

		[SerializeField]
		private HorizontalLayout _buttonLayout;

		[SerializeField]
		private GameObject _watchVideoButton;

		[SerializeField]
		private UIButtonOverlayOff _videoButtonOverlay;

		[SerializeField]
		private GameObject _videoButtonNormalState;

		[SerializeField]
		private UILabel _videoButtonFreeLabel;

		[SerializeField]
		private UIWidget _videoTvIconContainer;

		[SerializeField]
		private GameObject _videoTvIconPrefab;

		private GameObject _videoTvIcon;

		private GameObject _hoverboardUIModel;

		private GameObject _headstartUIModel;

		private GameObject _scoreboosterUIModel;

		private GameObject _coinboxFundsDisabled;

		private static readonly Vector3 HOVERBOARD_POSITION_OFFSET;

		private static readonly Vector3 HOVERBOARD_ROTATION;

		private static readonly Vector3 HOVERBOARD_SCALE;

		private static readonly Vector3 HEADSTART_POSITION_OFFSET;

		private static readonly Vector3 HEADSTART_ROTATION;

		private static readonly Vector3 HEADSTART_SCALE;

		private static readonly Vector3 SCOREBOOSTER_POSITION_OFFSET;

		private static readonly Vector3 SCOREBOOSTER_ROTATION;

		private static readonly Vector3 SCOREBOOSTER_SCALE;

		private SellConsumablesHelper _consumablesHelper;

		private float _originalGlowAlpha;

		private Vector3 _originalGlowScale;

		private VideoButtonTrackingState _videoButtonTrackingState;

		private bool isVideoPlaying { get; set; }

		private bool isInRun => false;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		public override void LoseFocus()
		{
		}

		public override void GainFocus()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void SetSizeToNoCoinBox()
		{
		}

		private void SetSizeToAddedCoinBox()
		{
		}

		private void AdjustSizeForCoinbox(bool coinboxEnabled)
		{
		}

		private void Setup(SellableConsumable consumable)
		{
		}

		private void UpdateVideoButtonState()
		{
		}

		private void OnPowerupAmountChanged(UpgradeType upgradeType, int amount)
		{
		}

		private void TrackConsumablePurchase(bool playedVideo)
		{
		}

		[UsedImplicitly]
		public void OnCoinsButtonClicked()
		{
		}

		private bool ShouldShowVideoButton()
		{
			return false;
		}

		[NotNull]
		private string GetCooldownId()
		{
			return null;
		}

		[UsedImplicitly]
		public void OnVideoButtonClicked()
		{
		}

		private void OnFinishedWatchingVideo()
		{
		}

		public void OnVideoOverlayClosed()
		{
		}

		public void OnApplicationResumed()
		{
		}

		private void SwitchVideoButtonToNormalState()
		{
		}

		[UsedImplicitly]
		public void BackgroundClicked()
		{
		}

		private void Setup3DModels()
		{
		}

		private void Reposition3DModels()
		{
		}

		private void Reset3DModelScales()
		{
		}

		private void Show3DModel(UpgradeType type)
		{
		}

		private void Hide3DModels()
		{
		}

		private void SetupCoinbox()
		{
		}

		private IEnumerator PerformAnimation(float delay = 0f)
		{
			return null;
		}
	}
}

using System.Collections;
using JetBrains.Annotations;
using Missions;
using UI.Generic.Layout;
using UI.Screens;
using UnityEngine;

namespace UI
{
	public class AwardCellHelper : MonoBehaviour
	{
		private enum AwardCellState
		{
			NotSet = 0,
			SocialNetworksLocked = 1,
			PreviewInProgress = 2,
			InProgress = 3,
			Collectible = 4,
			PreviewFinished = 5,
			Finished = 6
		}

		private const string AWARD_IN_PROGRESS_DESCRIPTION_HEX_COLOR = "[2486BB]";

		private const string AWARD_IN_PROGRESS_VALUE_HEX_COLOR = "[004A7D]";

		private const string AWARD_COMPLETE_DESCRIPTION_HEX_COLOR = "[549133]";

		private const string AWARD_COMPLETE_VALUE_HEX_COLOR = "[015A01]";

		private const string END_COLOR_SYMBOL = "[-]";

		private static readonly Color32 COMPLETED_TITLE_TEXT_COLOR;

		private static readonly Color32 ACTIVE_TITLE_TEXT_COLOR;

		private static readonly Color32 ACTIVE_TITLE_TEXT_SHADOW_COLOR;

		private static readonly Color32 COMPLETED_TITLE_TEXT_SHADOW_COLOR;

		private static readonly Color32 COLLECTIBLE_SEGMENT_BACKGROUND_COLOR;

		private static readonly Color32 PROGRESS_SEGMENT_BACKGROUND_COLOR;

		private static readonly Color32 COMPLETE_SEGMENT_BACKGROUND_COLOR;

		private static readonly Color32 REWARD_BIG_BACKGROUND_FINISHED_COLOR;

		private static readonly Color32 REWARD_BIG_BACKGROUND_IN_PROGRESS_COLOR;

		private static readonly Color32 REWARD_BIG_BACKGROUND_COLLECTIBLE_COLOR;

		private static readonly Color32 EFFECT_INITIAL_COLOR;

		private static readonly Color32 MYSTERYBOX_BACKGROUND_PROGRESS_COLOR;

		private static readonly Color32 MYSTERYBOX_BACKGROUND_FINISHED_COLOR;

		[SerializeField]
		private AudioClip _awardTierUnlockSound;

		[SerializeField]
		private AwardCollectibleHelper _mainGoalElementsHelper;

		[SerializeField]
		private GameObject _expandedParent;

		[SerializeField]
		private UILabel _missionTitle;

		[SerializeField]
		private UILabel _missionTextDescription;

		[SerializeField]
		private GameObject _missionIconsDescriptionParent;

		[SerializeField]
		private UISprite _cellBackground;

		[SerializeField]
		private GameObject _collectButtonParent;

		[SerializeField]
		private UILabel _collectButtonLabel;

		[SerializeField]
		private UISprite _progressIconsBG;

		[SerializeField]
		private GameObject _progressBarParent;

		[SerializeField]
		private UISlider _progressBarSlider;

		[SerializeField]
		private GameObject _progressBarFG;

		[SerializeField]
		private GameObject _tieredParent;

		[SerializeField]
		private AwardTierHelper _notTieredParent;

		[SerializeField]
		private UISprite _rewardBigBG;

		[SerializeField]
		private UILabel _previewCompleteLabel;

		[SerializeField]
		private GameObject _loginFBButton;

		[SerializeField]
		private GameObject _loginButtonContents;

		[SerializeField]
		private GameObject _connectingButtonContents;

		[SerializeField]
		private Layout _connectingContentsLayout;

		[SerializeField]
		private Layout _loginContentLayout;

		[SerializeField]
		private UISprite _loginFBButtonFill;

		[SerializeField]
		private UILabel _loginFBLabel;

		[SerializeField]
		private UILabel _connectingLabel;

		[SerializeField]
		private AwardTierHelper[] _tierIconHelpers;

		[SerializeField]
		private UISprite _tierEffectSprite;

		[SerializeField]
		private UISprite _noTierEffectSprite;

		[SerializeField]
		private AwardCollectibleHelper[] _goalIcons;

		[SerializeField]
		private UISprite _mysteryBoxIcon;

		[SerializeField]
		private UISprite _mysteryBoxArrowBackground;

		[SerializeField]
		private UILabel _progressAmount;

		[SerializeField]
		private GameObject _rewardContentParent;

		[SerializeField]
		private UILabel _rewardAmount;

		[SerializeField]
		private HorizontalLayout _rewardContentLayout;

		[SerializeField]
		private GameObject _stickerParent;

		[SerializeField]
		private UISprite _stickerIconSprite;

		[SerializeField]
		private UISprite _stickerIconNew;

		[SerializeField]
		private UISprite _stickerSprite;

		[SerializeField]
		private Animation wiggleAnimation;

		[SerializeField]
		private BoxCollider _loginCollider;

		[SerializeField]
		private UISprite _socialLock;

		private string[] _mainTierGoalSpriteNames;

		private string[] _mysteryBoxIconNames;

		private const string DIAMOND_TIER_ITEM_BACKGROUND_SPRITE_NAME = "icon_diamond_award_bg";

		private const string COLLECTIBLE_DIAMOND_TIER_ITEM_BACKGROUND_SPRITE_NAME = "icon_diamond_award_collect_bg";

		private const string COMPLETED_GOAL_ICON_BACKGROUND_SPRITE_NAME = "icon_award_bg_completed";

		private const string COLLECTIBLE_GOAL_ICON_BACKGROUND_SPRITE_NAME = "icon_award_collect_bg";

		private const string IN_PROGRESS_GOAL_ICON_BACKGROUND_SPRITE_NAME = "icon_award_bg";

		private float soundVolume;

		private float soundPitch;

		private AwardCellState _currentCellState;

		private AwardsScreen _awardsScreen;

		private bool _hasManyTiers;

		private Award _currentAward;

		private bool _enablePreview;

		private float _animationLerpFactor;

		private bool _isConnectedToFacebook;

		private void OnDisable()
		{
		}

		public void InitCell(Award award, AwardsScreen awardsScreen)
		{
		}

		private int GetNbToAnimate()
		{
			return 0;
		}

		private AwardCellState GetCellState()
		{
			return AwardCellState.NotSet;
		}

		private void SetupCellStructure()
		{
		}

		private void SetupCellContent()
		{
		}

		private void SetupCellColors()
		{
		}

		private string FindBackgroundToUse(bool mainGoalIcon)
		{
			return null;
		}

		private int GetTierNumberToEnable()
		{
			return 0;
		}

		[UsedImplicitly]
		public void CollectRewardClicked()
		{
		}

		[UsedImplicitly]
		public void FacebookLoginClicked()
		{
		}

		private IEnumerator AnimateChangingOfTierSprite(UISprite effectSprite, AwardTierHelper tierIconToChange)
		{
			return null;
		}

		private IEnumerator AnimateEffectColor(UISprite spriteToAnimate, Color color1, Color color2, float speedFactor = 1f)
		{
			return null;
		}

		private void SetFBLoginButtonToNormalState()
		{
		}

		private void SetFBLoginButtonToConnectingState()
		{
		}
	}
}

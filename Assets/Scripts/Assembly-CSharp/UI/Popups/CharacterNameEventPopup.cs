using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.Generic;
using UnityEngine;

namespace UI.Popups
{
	public class CharacterNameEventPopup : UIPopup
	{
		private enum HorizontalScrollDirections
		{
			Left = -1,
			Right = 1
		}

		[SerializeField]
		private GameObject _characterScrollAnchor;

		[SerializeField]
		private GameObject _categoryModelAnchor;

		[SerializeField]
		private GameObject _skipWithKeysButtonWidget;

		[SerializeField]
		private GameObject _skipWithAdButtonWidget;

		[SerializeField]
		private GameObject _completeSignWidget;

		[SerializeField]
		private GameObject _centerAnchor;

		[SerializeField]
		private GameObject _overlayClipAnchor;

		[SerializeField]
		private GameObject _selectButtonPrefab;

		[SerializeField]
		private GameObject _eventDescriptionBox;

		[SerializeField]
		private UILabel _eventDescriptionBoxName;

		[SerializeField]
		private GameObject _eventDescriptionBoxActive;

		[SerializeField]
		private UILabel _eventDescriptionBoxTitleInactive;

		[SerializeField]
		private UILabel _eventDescriptionTitleActive;

		[SerializeField]
		private UILabel _eventDescriptionBoxNameActive;

		[SerializeField]
		private UILabel _eventDescriptionBoxNameActiveShadow;

		[SerializeField]
		private UILabel _firstTitle;

		[SerializeField]
		private UILabel _secondTitle;

		[SerializeField]
		private UILabel _skipButtonKeyAmount;

		[SerializeField]
		private GameObject _lpModelPrefab;

		[SerializeField]
		private UISprite _topSplatSprite;

		[SerializeField]
		private GameObject _superMysteryBoxIcon;

		[SerializeField]
		private GameObject _movieIcon;

		[SerializeField]
		private GameObject _danceIcon;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		private TimerHelper _timer;

		private GameObject _lpModel;

		private List<KeyValuePair<Characters.CharacterId, CharacterScreenController>> _characterControllers;

		private int _scrollPopulationStartFromSlot;

		private int _currentlyFocusedIndex;

		private bool _isFirstFocused;

		private bool _isLastFocused;

		private CharacterNameEventManager _characterNameEventManager;

		private CharacterSelectButton _selectButton;

		private BoxCollider _skipWithKeysButtonCollider;

		private BoxCollider _skipWithAdButtonCollider;

		private const float DEFAULT_SCALE_FACTOR = 9f;

		private const float FOCUSED_SCALE_FACTOR = 12f;

		private const float DEFAULT_Y_POSITION_ON_SCROLL = 0f;

		private const float FOCUSED_Y_POSITION_ON_SCROLL = -9f;

		private const float DEFAULT_FREEZE_VALUE = 1f;

		private const float FOCUSED_FREEZE_VALUE = 0f;

		private const float ANIMATION_SPEED_FACTOR = 2f;

		private const float SPACING_BETWEEN_CHARACTERS = 76f;

		private const string ONLINESETTINGS_ALLOW_SKIP_WITH_ADS_KEY = "character_name_event_skip_with_ads";

		private const bool DEFAULT_ALLOW_SKIP_WITH_ADS = true;

		private const string ONLINE_SETTING_EVENT_ELEMENT_NEW_POSITION_OFFSET = "event_popup_element_new_position_offset";

		private const string ONLINE_SETTING_EVENT_ELEMENT_NEW_ROTATION = "event_popup_element_new_rotation";

		private const string ONLINE_SETTING_EVENT_ELEMENT_NEW_SCALE = "event_popup_element_new_scale";

		private readonly Vector3 _lpPositionOffset;

		private readonly Vector3 _lpRotation;

		private readonly Vector3 _lpScale;

		private readonly Color32 _timerBackgroundColor;

		private readonly Color32 _timerContentColor;

		private bool isAllowedToSkipWithAds => false;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void SetActiveCharacterNameEventManager()
		{
		}

		private void InitializeSelectButton()
		{
		}

		private void InitializeTimer()
		{
		}

		private void ReloadSelectButton(Characters.CharacterId charId, int themeIndex)
		{
		}

		private void UpdateSkipButtonState()
		{
		}

		private void OnSelectCharacter()
		{
		}

		protected override void Show()
		{
		}

		private void InitCategorySpecificElements()
		{
		}

		private void SetActiveIfExists(GameObject go, bool state)
		{
		}

		private void SetSkipButtonCollidersEnabled(bool state)
		{
		}

		protected override void Hide()
		{
		}

		private void ClearScrollListOfCharacters()
		{
		}

		private void InitScrollWithCharacterModels()
		{
		}

		private void InsertCharacterIntoModelsList(Characters.CharacterId characterId, int focusedIndex)
		{
		}

		private void CreateAndPositionLP3DElements()
		{
		}

		private void PositionModelOnSprite(UISprite tracker, GameObject objectToPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
		}

		private IEnumerator DelayPositioning(UISprite tracker, GameObject objectToPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
			return null;
		}

		private Vector3 VerifySettingOnline(string key, Vector3 defaultVal)
		{
			return default;
		}

		private void EnableUIElementsForList()
		{
		}

		private void RefreshDescriptionBox()
		{
		}

		private void SetInactiveCharacterBox(string descriptionLine1, string descriptionLine2)
		{
		}

		private void SetActiveCharacterBox(string descriptionLine1, string descriptionLine2)
		{
		}

		private void StartTimer()
		{
		}

		private void StopTimer()
		{
		}

		[UsedImplicitly]
		public void OnSkipClicked()
		{
		}

		[UsedImplicitly]
		public void OnSkipWithAdClicked()
		{
		}

		private void OnSkipWithAdSuccessful()
		{
		}

		private void ScrollToNextCharacter()
		{
		}

		private void ScrollListTo(int currentCharacterIndex)
		{
		}

		private IEnumerator AnimateScrollBar(HorizontalScrollDirections direction, float amount, float speedFactor)
		{
			return null;
		}

		private IEnumerator AnimateCharacter(CharacterScreenController characterController, float scaleStartValue, float scaleEndValue, float positionStartValue, float positionEndValue, float freezeStart, float freezeEnd, float speedFactor)
		{
			return null;
		}

		private bool IsFilteredCharacter(char newChar)
		{
			return false;
		}

		public void HidePopupIfNeeded()
		{
		}
	}
}

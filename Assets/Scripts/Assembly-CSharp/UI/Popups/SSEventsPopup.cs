using System;
using System.Collections;
using System.Collections.Generic;
using Info;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class SSEventsPopup : UIPopup
	{
		[Serializable]
		private class EventTypeGameObjectPair
		{
			public SSEventType eventType;

			public GameObject gameObject;
		}

		[SerializeField]
		private List<EventTypeGameObjectPair> _stateGameObjects;

		private const string ONLINE_SETTING_EVENT_ELEMENT_NEW_POSITION_OFFSET = "event_popup_element_new_position_offset";

		private const string ONLINE_SETTING_EVENT_ELEMENT_NEW_ROTATION = "event_popup_element_new_rotation";

		private const string ONLINE_SETTING_EVENT_ELEMENT_NEW_SCALE = "event_popup_element_new_scale";

		private Color32 _timerBackgroundColor;

		private Color32 _timerContentColor;

		private static Vector3 SPECIAL_POWER_BOARD_POSITION_OFFSET;

		private static Vector3 SPECIAL_POWER_BOARD_ROTATION;

		private static Vector3 SPECIAL_POWER_BOARD_SCALE;

		private static Vector3 LIMITED_CHAR_POSITION_OFFSET;

		private static Vector3 LIMITED_CHAR_ROTATION;

		private static Vector3 LIMITED_CHAR_SCALE;

		private static Vector3 CHARACTER_DAY_MODEL_POSITION_OFFSET;

		private static Vector3 CHARACTER_DAY_MODEL_ROTATION;

		private static Vector3 CHARACTER_DAY_MODEL_SCALE;

		private static Vector3 MYSTERY_POWERUP_POSITION_OFFSET;

		private static Vector3 MYSTERY_POWERUP_ROTATION;

		private static Vector3 MYSTERY_POWERUP_SCALE;

		private GameObject _specialPowerBoard;

		private GameObject _limitedCharacter;

		private GameObject _mysteryPowerup;

		[SerializeField]
		private UISprite _bgFill;

		[SerializeField]
		private UISprite _bgOutline;

		[SerializeField]
		private UISprite _closeButton;

		[SerializeField]
		private UIWidget _topAlign;

		[SerializeField]
		private UIWidget _bottomAlign;

		[SerializeField]
		private UILabel _eventTitleLine1;

		[SerializeField]
		private UILabel _eventTitleLine2;

		[SerializeField]
		private UILabel _checkItOutLabel;

		[SerializeField]
		private UILabel _messageTitleLabel;

		[SerializeField]
		private UILabel _messageSecondTitleLabel;

		[SerializeField]
		private GameObject _twoLinesDescription;

		[SerializeField]
		private Layout _twoLinesLayout;

		[SerializeField]
		private GameObject _jackpotBottomElements;

		[SerializeField]
		private GameObject _jackpotTopElements;

		[SerializeField]
		private GameObject _jackpotTopElementsHearts;

		[SerializeField]
		private GameObject _jackpotTopElementsNormal;

		[SerializeField]
		private GameObject _goToItemButton;

		[SerializeField]
		private UILabel _jackpotsDescriptionLabel;

		[SerializeField]
		private UILabel _MBJackpotLabel;

		[SerializeField]
		private UILabel _SMBJackpotLabel;

		[SerializeField]
		private UISprite _coinLeft;

		[SerializeField]
		private UISprite _coinRight;

		[SerializeField]
		private UISprite _bottomDescriptionBoxSprite;

		[SerializeField]
		private UISprite _topSplatSprite;

		[SerializeField]
		private UISprite _glowEffectSprite;

		[SerializeField]
		private List<UISprite> _listBgStripes;

		[SerializeField]
		private GameObject _mysteryPowerupPrefab;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		private TimerHelper _timer;

		private const float COIN_SPRITE_OFFSET = 2f;

		private IEventManager _activeEventManager;

		private const int DIMENSIONS_BG_FILL_NORMAL_EVENT = 213;

		private const int DIMENSIONS_BG_FILL_CHECK_OUT_ITEM_EVENT = 280;

		private const int DIMENSIONS_BG_FILL_EXTENDED_CHECK_OUT_ITEM_EVENT = 305;

		private const int DESCRIPTION_BOX_NORMAL_HEIGHT = 80;

		private const int DESCRIPTION_BOX_EXTENDED_HEIGHT = 105;

		private Characters.CharacterId? _cachedCharacterID;

		private int _cachedCharacterOutfitIndex;

		private Boards.BoardId? _cachedBoardID;

		private List<SSEventCategory> _supportedCategories;

		private List<Characters.CharacterId> _specialItemUnsupportedCharacters;

		protected override float screenOffset => 0f;

		private bool IsSpecialItemAllowed(Characters.CharacterId characterID)
		{
			return false;
		}

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void InitializeTimer()
		{
		}

		private void UpdateUIElements()
		{
		}

		private void SetCategorySpecificElements()
		{
		}

		private SSEventCategory GetEventCategory()
		{
			return SSEventCategory.None;
		}

		private void SetLabelsTexts()
		{
		}

		private void StartTimer()
		{
		}

		private void StopTimer()
		{
		}

		private void PresentCurrentEventAvailable()
		{
		}

		private void HandleSplatPositionChange()
		{
		}

		private void SetExtraSettingsForState(SSEventType eventType)
		{
		}

		private void PositionMysteryPowerup3DElements()
		{
		}

		private void PositionCoinIcons()
		{
		}

		private void AddBoard3DElement(SSEventType eventType)
		{
		}

		private void AddLimitedCharacter3DElements(SSEventType eventType)
		{
		}

		private GameObject PlaceModelUnderAnchor(GameObject model, Transform anchor, int layer)
		{
			return null;
		}

		private GameObject PlacePrefabUnderAnchor(GameObject prefab, Transform anchor, int layer)
		{
			return null;
		}

		private Vector3 VerifySettingOnline(string key, Vector3 defaultVal)
		{
			return default;
		}

		private void DisableAllStates()
		{
		}

		public static void ShowIfNeeded()
		{
		}

		private void HidePopupIfNeeded()
		{
		}

		[UsedImplicitly]
		public void GoToEventItem()
		{
		}

		private void PositionModelOnSprite(UISprite tracker, GameObject objectToPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
		}

		private IEnumerator DelayPositioning(UISprite tracker, GameObject objectToPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
			return null;
		}
	}
}

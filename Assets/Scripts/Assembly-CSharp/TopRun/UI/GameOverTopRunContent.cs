using System;
using System.Collections;
using System.Collections.Generic;
using TopRun.Internal;
using UI;
using UI.Generic.Layout;
using UI.KScrollView;
using UnityEngine;

namespace TopRun.UI
{
	public class GameOverTopRunContent : MonoBehaviour
	{
		private class TopRunListAdapter : ListAdapter<TopRunCell>
		{
			private GameObject _playerPrefab;

			private GameObject _rankHeaderPrefab;

			private GameObject _spacePrefab;

			private GameObject _emptyCell;

			private const int PLAYER_PREFAB = 0;

			private const int RANK_PREFAB = 1;

			private const int SPACE_CELL = 2;

			private const int EMPTY_CELL = 3;

			private const int FACEBOOK_BUTTON = 4;

			public TopRunListAdapter(List<TopRunCell> topRunListT, GameObject playerCell, GameObject headerCell, GameObject spaceCell, GameObject emptyCellPrefab)
				: base((List<TopRunCell>)null)
			{
			}

			public void SetNewDataList(List<TopRunCell> topRunListT)
			{
			}

			public override int GetModelType(int index)
			{
				return 0;
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
			{
				return null;
			}
		}

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UISprite _flagSprite;

		[SerializeField]
		private UILabel _countryLabel;

		[SerializeField]
		private Layout _countryLayout;

		[SerializeField]
		private GameObject _playerPrefab;

		[SerializeField]
		private GameObject _rankHeaderPrefab;

		[SerializeField]
		private GameObject _spaceCell;

		[SerializeField]
		private GameObject _emptyCell;

		[SerializeField]
		private FacebookLoginPromotion _facebookLoginContent;

		[SerializeField]
		private GameObject _normalStateContainer;

		[SerializeField]
		private TopRunNormalStateHelper _normalStatePrefab;

		private TopRunNormalStateHelper _normalStateHelper;

		[SerializeField]
		private GameObject _resultStateContainer;

		[SerializeField]
		private GameObject _resultStatePrefab;

		private GameObject _resultStateElement;

		[SerializeField]
		private GameObject _offlineState;

		[SerializeField]
		public GameObject loadingOverlay;

		[SerializeField]
		private UISprite _loadingOverlayBackground;

		[SerializeField]
		private ScrollView _topRunListView;

		[SerializeField]
		private UIPanel _scrollPanel;

		[SerializeField]
		private GameObject _globalStateNormal;

		[SerializeField]
		private GameObject _globalStateMaintenance;

		[SerializeField]
		private UILabel _maintenanceLabel1;

		[SerializeField]
		private UILabel _maintenanceLabel2;

		[SerializeField]
		private UILabel _maintenanceLabel3;

		[SerializeField]
		private Layout _maintenanceLabelLayout;

		[SerializeField]
		private UIWidget _maintenanceCharacterGuide;

		private CharacterScreenController _maintenanceCharacter;

		private TopRunListAdapter _adapter;

		private TopRunStates _currentState;

		private bool _isLoading;

		private List<TopRunCell> _contentList;

		private const int NO_MEDAL_RANK_THRESHOLD = 4;

		private const int SCROLL_PANEL_NORMAL_OFFSET = -5;

		private const int SCROLL_PANEL_RESULTS_OFFSET = -55;

		private const int POSITION_OFFSET_IN_LIST = 2;

		private bool _hasInitialised;

		private bool _alreadyShowingPopup;

		private void Init()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnPopupShown(string screenName)
		{
		}

		private void OnLastPopupClosed()
		{
		}

		private void TournamentChanged(object sender, EventArgs eventArg)
		{
		}

		private void OnApplicationResumed()
		{
		}

		private void RefreshAdapterIfDataChanged()
		{
		}

		private IEnumerator RefreshAdapterListDelayed(int frames)
		{
			return null;
		}

		private IEnumerator AnimateMedalAfterSeconds(float seconds)
		{
			return null;
		}

		private TopRunPlayerCell GetPlayerScriptFromList()
		{
			return null;
		}

		private void OnPlayerChanged(object o, PlayerInfoChangedEventArgs eventArg = null)
		{
		}

		private void ScrollToMyPosition()
		{
		}

		private int GetMyIndexInTheList()
		{
			return 0;
		}

		private void RefreshOrFetchNewTournament()
		{
		}

		private void SetCurrentState()
		{
		}

		private void ForceUpdateAnchors()
		{
		}

		private void SetScreenTop_UI()
		{
		}

		private void SetListContent()
		{
		}

		private void AddFacebookButtonAfterMe(ref bool isFacebookButtonAdded)
		{
		}

		private Player GetMyPlayerProfile(bool hasScore = true)
		{
			return null;
		}

		private void SetMaintenanceLabels()
		{
		}

		private void DestroyMaintenanceCharacterModel()
		{
		}

		private void CreateMaintenanceCharacterModel()
		{
		}

		private static GameObject PlaceModelUnderAnchor(GameObject model, Transform anchor, int layer)
		{
			return null;
		}

		private static void PositionModelOnSprite(UIWidget tracker, GameObject objectToPosition, Vector3 positionOffset, Vector3 newRotation, Vector3 newScale)
		{
		}
	}
}

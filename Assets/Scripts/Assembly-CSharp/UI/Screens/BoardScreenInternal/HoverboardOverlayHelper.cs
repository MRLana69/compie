using Info;
using UnityEngine;

namespace UI.Screens.BoardScreenInternal
{
	public class HoverboardOverlayHelper : MonoBehaviour
	{
		private Boards.BoardId _cachedBoardId;

		private bool _currentlySelected;

		private int _placementIndex;

		private Transform _trackerTransform;

		private Camera _3DClipCam;

		private Camera _2DOverlayCam;

		private Transform _cachedTransform;

		private float _topOverlayMinX;

		private float _topOverlayMaxX;

		private float _currentDistFromCenter;

		private bool _dirtyDist;

		private bool _hasEventBeenTried;

		private Boards.BoardId? _eventBoardId;

		[SerializeField]
		private Transform _topOverlay;

		[SerializeField]
		private UISprite _newBubble;

		[SerializeField]
		private UISprite _limitedBubble;

		[SerializeField]
		private UISprite _limitedIcon;

		[SerializeField]
		private UISprite _giftBubble;

		[SerializeField]
		private UISprite _eventBubble;

		[SerializeField]
		private Transform _bottomOverlay;

		[SerializeField]
		private UISprite _ownedSprite;

		[SerializeField]
		private UISprite _selectedSprite;

		[SerializeField]
		private UISprite _trialSprite;

		private bool _boardIsOwned;

		private bool _shouldShowTrial;

		private bool _shouldShowSelected;

		public float currentDistFromCenter
		{
			set
			{
			}
		}

		public void Init(int index, Boards.BoardId id, Transform transformToTrack)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void Destroy()
		{
		}

		private void HandleBoardUnlock(Boards.BoardId boardID)
		{
		}

		private void RefreshEvent()
		{
		}

		public void SelectedInMenu()
		{
		}

		public void RefreshSelected(bool selected)
		{
		}

		private bool BoardHasFreeThemes(Boards.BoardId boardId)
		{
			return false;
		}

		private Boards.BoardId? EventBoard()
		{
			return null;
		}

		public int GetIndex()
		{
			return 0;
		}

		public Boards.BoardId GetBoardType()
		{
			return Boards.BoardId.normal;
		}

		private void Update()
		{
		}

		private void RefreshBottomIndicators()
		{
		}

		private void LateUpdate()
		{
		}

		private bool IsBoardFree(Boards.BoardId boardId)
		{
			return false;
		}
	}
}

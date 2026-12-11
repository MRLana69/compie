using JetBrains.Annotations;
using SYBO.Subway.Info;
using UnityEngine;

namespace UI.Screens.CharacterScreenInternal
{
	public class ScrollListCharacterUI : MonoBehaviour
	{
		public bool isEnabled;

		private Characters.CharacterId _cachedId;

		private Characters.Model _cachedCharacterModel;

		private Camera _3DClipCam;

		private Camera _2DOverlayCam;

		private bool _hasInited3D;

		private Transform _cachedTransform;

		private Transform _headTransform;

		private Transform _chestTransform;

		[SerializeField]
		private Transform _headTrack;

		[SerializeField]
		private float _xOffset;

		[SerializeField]
		private float _yOffset;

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
		private UISprite _collectBubble;

		[SerializeField]
		private Transform _feetTrack;

		[SerializeField]
		private UISprite _ownedSprite;

		[SerializeField]
		private UISprite _selectedSprite;

		[SerializeField]
		private GameObject _loadingUIContainer;

		private Characters.CharacterId? _eventCharId;

		private bool _isCharacterOwned;

		public void Init(Characters.CharacterId id, bool isCentered, Transform transformToTrack)
		{
		}

		public void Init2D(Characters.CharacterId id, bool isCentered)
		{
		}

		public void Init3D(Transform transformToTrack)
		{
		}

		public void OnModelDestroyed()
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

		private void OnDestroy()
		{
		}

		private void EnableEventRelatedElements()
		{
		}

		public void CenteredInMenu()
		{
		}

		public void RefreshUI(bool isCenterCharacter)
		{
		}

		private Characters.CharacterId? EventCharacter()
		{
			return null;
		}

		[UsedImplicitly]
		private void Update()
		{
		}

		private void UpdateSelection(bool shouldShowOwned)
		{
		}

		private void HandleCharacterUnlocked(Characters.CharacterId characterID, bool wasRestore)
		{
		}

		[UsedImplicitly]
		private void LateUpdate()
		{
		}
	}
}

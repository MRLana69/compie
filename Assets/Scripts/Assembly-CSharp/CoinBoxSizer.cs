using UnityEngine;

public class CoinBoxSizer : MonoBehaviour
{
	[SerializeField]
	private UISprite _addFundsSprite;

	[SerializeField]
	private UISprite _grayFGCoins;

	[SerializeField]
	private UISprite _coinIcon;

	[SerializeField]
	private UISprite _grayFGKeys;

	[SerializeField]
	private UISprite _keyIcon;

	[SerializeField]
	private UISprite _shadow;

	[SerializeField]
	private GameObject _fundsParent;

	[SerializeField]
	private GameObject _coinsParent;

	[SerializeField]
	private GameObject _keysParent;

	[SerializeField]
	private BoxCollider _boxCollider;

	public UILabel coinAmountLabel;

	public UILabel keyAmountLabel;

	private UIAnchor parentAnchor;

	private bool _updateAutomatically;

	private bool _shadowEnabled;

	private float _cachedCoinsFGWidth;

	private float _cachedCoinIconWidth;

	private float _cachedCoinIconOffset;

	private float _cachedKeysFGWidth;

	private float _cachedKeysIconWidth;

	private float _depthOffset_default;

	private float _shadowWidthOffset;

	private float COINS_FG_SCALE_OFFSET;

	private float KEYS_FG_SCALE_OFFSET;

	private const float BOX_COLLIDER_DEPTH = -15f;

	private bool isInitialized;

	private UIPanel _panel;

	public bool updateAutomatically
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void Init(UIWidget widgetAnchor, bool fundsEnabled, bool coinsEnabled, bool keysEnabled, float xOffset_custom = 0f, float yOffset_custom = 0f, float zOffset_custom = 0f)
	{
	}

	public void UpdatePosition(UIWidget widgetAnchor, float xOffset, float yOffset, float zOffset)
	{
	}

	private void SetShadow()
	{
	}

	private void CacheCoinsSegmentElements()
	{
	}

	private void CacheKeysSegmentElements()
	{
	}

	private void EnableElements(bool fundsEnabled, bool coinsEnabled, bool keysEnabled)
	{
	}

	private void PlaceSegments()
	{
	}

	private void ScaleElementsThatStretchTheBox()
	{
	}

	private Vector3 CalculateCoinboxPosition(UIWidget widgetAnchor, Vector3 defaultPosition, float xOffset_custom, float yOffset_custom)
	{
		return default;
	}

	private Vector2 CalculateDistanceToBounds(UIWidget widget)
	{
		return default;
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

	private void OnCoinsChanged()
	{
	}

	private void OnKeysChanged()
	{
	}

	public void AdjustCoinsSegmentSize()
	{
	}

	private void _AdjustKeysSegmentSize()
	{
	}
}

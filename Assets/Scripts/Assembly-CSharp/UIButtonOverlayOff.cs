using UnityEngine;

public class UIButtonOverlayOff : MonoBehaviour
{
	public enum ButtonType
	{
		Custom = 0,
		Primary = 1,
		Secondary = 2,
		Tertiary = 3,
		Facebook = 4,
		Footer_back = 8,
		Footer_me = 9,
		Footer_friends = 10,
		Footer_shop = 11,
		Seasonal = 12,
		SocialGrey = 13,
		Exit = 17
	}

	public GameObject fillWithPrimeColor;

	private Color _originalFillColor;

	private UIWidget _fillSprite;

	[SerializeField]
	private UISprite _overlay;

	private bool _initDone;

	private bool _buttonStateLocked;

	public ButtonType buttonType;

	private ButtonColorScheme _buttonColorScheme;

	private void Awake()
	{
	}

	public void SetButtonType(ButtonType type)
	{
	}

	private void Init()
	{
	}

	private void ApplyDefaultColors()
	{
	}

	public void GoToNormalState()
	{
	}

	public void GoToNotAvailableState()
	{
	}

	public void GoToSelectedState()
	{
	}

	public void LockState(bool locked)
	{
	}

	protected virtual void OnPress(bool isPressed)
	{
	}

	public void ButtonPressed(bool isPressed)
	{
	}
}

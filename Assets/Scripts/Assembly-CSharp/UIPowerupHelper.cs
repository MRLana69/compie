using Info;
using UnityEngine;

public class UIPowerupHelper : MonoBehaviour
{
	private enum FadeTarget
	{
		white = 0,
		green = 1,
		darkgreen = 2,
		none = 3
	}

	[SerializeField]
	private UISlider slider;

	[SerializeField]
	private UISprite sliderBG;

	[SerializeField]
	private UISprite icon;

	[SerializeField]
	private UISprite iconBG;

	[SerializeField]
	private UISprite iconBGMystery;

	[SerializeField]
	private UILabel amountLabel;

	[SerializeField]
	private UISprite foreground;

	[SerializeField]
	private GameObject container;

	private Color originalColor;

	private float sliderSteps;

	private bool _amountLabelRepositioned;

	private const float AMOUNT_LABEL_HIGH_RES_OFFSET = 0.5f;

	private const float COLOR_CHANGE_SPEED = 8.2343f;

	private IngameScreen _ingameScreen;

	private bool _inverse;

	private ActivePowerup _powerup;

	private Color32[] _colorTargets;

	private FadeTarget currentFadeTarget;

	private FadeTarget oldFadeTarget;

	private Color storedColor;

	private float lerpTime;

	private IngameScreen ingameScreen => null;

	private void Awake()
	{
	}

	private void OnDisable()
	{
	}

	private void OnEnable()
	{
	}

	private void ReturnToNormal()
	{
	}

	public void HidePowerupSlot()
	{
	}

	public void setContainerPosition(float x, float y, float z)
	{
	}

	public int getSliderWidth()
	{
		return 0;
	}

	public float getSliderHeight()
	{
		return 0f;
	}

	public void SetPowerupSlot(ActivePowerup powerup)
	{
	}

	private void FadingToWhiteToGreenToDarkGreen(bool sendInverse)
	{
	}
}

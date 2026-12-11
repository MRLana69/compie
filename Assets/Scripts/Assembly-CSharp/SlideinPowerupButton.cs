using System.Collections;
using UnityEngine;

public class SlideinPowerupButton : UIButtonSender
{
	public enum SlideInButtonType
	{
		scorebooster = 0,
		headstart = 1
	}

	private SlideinPowerupHelper _helper;

	private int _powerupNumber;

	[SerializeField]
	private GameObject _headstartModel;

	[SerializeField]
	private UISprite _background;

	private int _counter;

	private const float FADE_OUT_ANIMATION_SPEED_FACTOR = 2f;

	[SerializeField]
	private SlideInButtonType buttonType;

	public void InitSlideinButton(SlideinPowerupHelper helper, int powerupNumber)
	{
	}

	private void OnDisable()
	{
	}

	protected override void Send(bool isPressed)
	{
	}

	protected override void Send()
	{
	}

	public void OnPressButton()
	{
	}

	public void OnReleaseButton()
	{
	}

	private void SetPowerup2Color(bool animateIn)
	{
	}

	private void SetPowerup1Color(bool animateIn)
	{
	}

	private IEnumerator AnimateSpriteColor(UISprite spriteToAnimate, Color32 startValue, Color32 endValue, float speedFactor)
	{
		return null;
	}

	public void ResetPowerupButtonColorToInitial()
	{
	}
}

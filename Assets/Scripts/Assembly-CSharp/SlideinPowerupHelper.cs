using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Info;
using UnityEngine;

public class SlideinPowerupHelper : MonoBehaviour
{
	private enum SlideinPowerup
	{
		_notset = 0,
		powerup1 = 1,
		powerup2 = 2
	}

	[SerializeField]
	private SlideinPowerupButton powerup1Button;

	[SerializeField]
	private SlideinPowerupButton powerup2Button;

	[SerializeField]
	private Collider powerup1ButtonCollider;

	[SerializeField]
	private Collider powerup2ButtonCollider;

	[SerializeField]
	private UILabel powerup1AmountLabel;

	[SerializeField]
	private UILabel powerup2AmountLabel;

	[SerializeField]
	private UISprite _powerup1ButtonGlow;

	[SerializeField]
	private UISprite _powerup2ButtonGlow;

	private SpringPosition powerup1Spring;

	private SpringPosition powerup2Spring;

	private Vector3 powerup1PositionOff;

	private Vector3 powerup2PositionOff;

	private Vector3 powerup1PositionOn;

	private Vector3 powerup2PositionOn;

	private static SlideinPowerupHelper instance;

	private bool _hasInited;

	private bool _initialButtonGlowHasStarted;

	private int _currentHeadstartGear;

	private int _currentScoreboosterGear;

	private const float _DELAY_AMOUNT_FOR_HIDING_THE_POWERUP_BUTTONS = 5f;

	private const float ANIMATE_GLOW_SPEED = 5f;

	private const float SHORT_TIME_BETWEEN_ANIMATION = 0.1f;

	private const float LONG_TIME_BETWEEN_ANIMATION = 0.5f;

	private const float PAUSE_BETWEEN_ANIMATIONs = 1.4f;

	private const float DELAY_ANIMATION_AMOUNT_ON_PRESS_POWERUP_BUTTON = 1.5f;

	private const int MAX_AMOUNT_OF_SCOREBOOSTER_GEARS = 3;

	private const int MAX_AMOUNT_OF_HEADSTART_GEARS = 3;

	private const bool HIDE_ON_ZERO_PURCHASE = true;

	[CompilerGenerated]
	private static Action<int> m_OnHeadstartActivated;

	[CompilerGenerated]
	private static Action<int> m_OnScoreBoostActivated;

	[CompilerGenerated]
	private static Action m_OnButtonsShow;

	[CompilerGenerated]
	private static Action m_OnButtonsHide;

	public float DELAY_AMOUNT_FOR_HIDING_THE_POWERUP_BUTTONS => 0f;

	public static SlideinPowerupHelper Instance => null;

	public static event Action<int> OnHeadstartActivated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<int> OnScoreBoostActivated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnButtonsShow
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnButtonsHide
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ScreenDidChange(string screenOrPopupName)
	{
	}

	private void InitHelper()
	{
	}

	private void OnPauseChange(bool pause)
	{
	}

	private void OnGameReviveOffer()
	{
	}

	private void OnGameRevived()
	{
	}

	private void OnMenuScreenShown()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnUpgradeUsed(UpgradeType upgradeType, int newAmount)
	{
	}

	public void ShowPowerups()
	{
	}

	private void HideScorebooster()
	{
	}

	private void HideHeadstart()
	{
	}

	private void ResetHeadstartButtonGlowColor()
	{
	}

	private void ResetScoreboosterButtonGlowColor()
	{
	}

	private void ResetButtonGlowInvokes()
	{
	}

	private IEnumerator DelayResumeButtonsGlow()
	{
		return null;
	}

	private void ResumeButtonsGlowColor()
	{
	}

	public void SlideinPowerupClicked(int powerupAsInt)
	{
	}

	public void ShowPowerup1()
	{
	}

	public void ShowPowerup2()
	{
	}

	public void HidePowerup1(bool instant = false)
	{
	}

	public void HidePowerup2(bool instant = false)
	{
	}

	private void FireHideEventIfNecessary()
	{
	}

	private void OnPowerup1ButtonAnimatedOut()
	{
	}

	private void OnPowerup2ButtonAnimatedOut()
	{
	}

	private void OnPowerupButtonAnimatedIn()
	{
	}

	private IEnumerator AnimateButtonBackground()
	{
		return null;
	}

	public bool ScoreboosterButtonIsActive()
	{
		return false;
	}

	public bool HeadstartButtonIsActive()
	{
		return false;
	}

	private IEnumerator AnimateButtonBackgrounGlow(UISprite sprite)
	{
		return null;
	}

	private IEnumerator AnimateSpriteColor(UISprite spriteToAnimate, Color32 startValue, Color32 endValue, float speedFactor)
	{
		return null;
	}

	private void UpdateAmountLabel(UILabel label, int amount)
	{
	}

	private void ResetScoreboosterGear()
	{
	}

	private void ResetHeadstartGear()
	{
	}

	private void LogPowerupActivated(int powerup, bool success)
	{
	}

	private void OnSellConsumableCompleted(UpgradeType upgradeType, int amountSold)
	{
	}

	private void HidePowerups()
	{
	}

	private void OnJetpackStart()
	{
	}

	private void OnPogostickStart()
	{
	}
}

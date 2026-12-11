using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UI.FreeStuff;
using UI.Screens.RewardManagement;
using UnityEngine;

public class MysteryBoxMultiplyButton : MonoBehaviour
{
	[SerializeField]
	private RewardForVideoButton _multiplyButton;

	[SerializeField]
	private GameObject _stickerGameObject;

	[SerializeField]
	private Animation _stickerAnimation;

	private const string ONLINESETTINGS_MYSTERY_BOX_DOUBLE_REWARD_CHANCE_KEY = "mystery_box_double_reward_chance";

	private const int DEFAULT_MYSTERY_BOX_DOUBLE_REWARD_CHANCE = 100;

	private const string ONLINESETTINGS_MYSTERY_BOX_DOUBLE_REWARD_ALLOW_KEYS_KEY = "mystery_box_double_reward_allow_keys";

	private const bool DEFAULT_MYSTERY_BOX_DOUBLE_REWARD_ALLOW_KEYS = false;

	private const string ONLINESETTINGS_ALWAYS_ON_AD_BUTTONS_DOUBLE_UP = "ad_buttons_double_up_always_on";

	private const bool ONLINESETTINGS_ALWAYS_ON_AD_BUTTONS_DEFAULT_VALUE = true;

	private CelebrationReward _rewardToMultiply;

	private bool _wasRewardMultiplied;

	private bool _isButtonEnabled;

	private Dictionary<CelebrationRewardType, Action> _multiplyRewardCallbacks;

	private Coroutine _animateButtonCoroutine;

	private Coroutine _animateAlphaCoroutine;

	private VideoButtonPayload _videoButtonPayload;

	private bool _hasSetDefaultButtonColorOnce;

	private int chance => 0;

	private VideoButtonPayload videoButtonPayload => null;

	private bool ChanceRoll()
	{
		return false;
	}

	private bool IsVideoAvailable()
	{
		return false;
	}

	public bool IsAdButtonAlwaysOnEnabled()
	{
		return false;
	}

	private bool IsMultipliable(CelebrationReward reward)
	{
		return false;
	}

	private bool IsValidOrigin(CelebrationReward reward)
	{
		return false;
	}

	public bool TryEnable(CelebrationReward rewardToMultiply, Dictionary<CelebrationRewardType, Action> doubleRewardCallbacks)
	{
		return false;
	}

	private IEnumerator AnimateButton()
	{
		return null;
	}

	private void ResetAnimationState()
	{
	}

	public void DisableButton()
	{
	}

	[UsedImplicitly]
	public void OnVideoWatched()
	{
	}

	private void OnMultipliedReward()
	{
	}

	private void OnEnable()
	{
	}

	private IEnumerator AnimateAlpha(UIWidget widget, float duration, float from, float to)
	{
		return null;
	}

	public void FlurryLogMultiplyResultAs(bool multiplied)
	{
	}

	public string GroupCoinsForFlurryLogging(int originalCoinAmount)
	{
		return null;
	}

	private void SetDefaultButtonColorOnce()
	{
	}

	private void Log(string msg, UnityEngine.Object context = null)
	{
	}
}

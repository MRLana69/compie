using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UI.VideoAdPrizes;
using UnityEngine;

public class QuickVideoButtonHelper : MonoBehaviour
{
	[SerializeField]
	private UISprite _defaultIconSprite;

	[SerializeField]
	private UIPanel _defaultMaskPanel;

	[SerializeField]
	private Transform _defaultRotateGlint;

	[SerializeField]
	private List<QuickVideoButtonPrizeIconSetup> _prizeIconSetups;

	[SerializeField]
	private UIWidget _flashOverlay;

	[SerializeField]
	private Animation _animation;

	private VideoAdPrize _currentVideoAdPrize;

	private const string EVENT_QUICKVIDEO_BUTTON_SHOWN = "Quick Video Ads Button Shown";

	private const string EVENT_ARG_QUICKVIDEO_VALUE_FORMAT = "step{0}|sinceDailyKeys{1}|{2}";

	private const string EVENT_ARG_QUICKVIDEO_SINCE_DAILY_KEYS = "SinceDailyKeys";

	[CompilerGenerated]
	private Action m_onVideoStarted;

	public event Action onVideoStarted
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

	[UsedImplicitly]
	private void OnClick()
	{
	}

	private IEnumerator StartVideoWithDelay()
	{
		return null;
	}

	public void SetPrize(VideoAdPrize prize)
	{
	}

	public void PlayAnimation()
	{
	}

	public void FlashOverlay()
	{
	}

	private IEnumerator FlashOverlayCoroutine()
	{
		return null;
	}

	public void DisableFlashOverlay()
	{
	}

	private void SetDefaultPrizeIconProperties()
	{
	}

	private void LogShownButtonToFlurry()
	{
	}
}

using System;
using System.Runtime.CompilerServices;
using SYBO.Ads.Configuration;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Ads.Utility;

public class EditorAd
{
	private const string AdCanvasTitle = "DUMMY_CANVAS";

	private const string AdPanelTitle = "DUMMY_PANEL";

	private const string AdLabelTimer = "Timer Label";

	private const string AdLabelCenter = "Center Label";

	private const string AdFont = "Arial.ttf";

	private readonly float _adOpenDelay;

	private readonly float _adCloseDelay;

	private readonly Color _backgroundColor;

	private readonly float _duration;

	private readonly float _failureRate;

	private readonly EditorAdConfiguration.WatchFailureType _failureType;

	private readonly int _canvasSortOrder;

	private readonly string _name;

	private GameObject _canvas;

	private bool _shouldClose;

	private Text _timerLabel;

	[CompilerGenerated]
	private Action m_OnShow;

	[CompilerGenerated]
	private Action m_OnClosed;

	[CompilerGenerated]
	private Action m_OnSuccess;

	public event Action OnShow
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

	public event Action OnClosed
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

	public event Action OnSuccess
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

	public EditorAd(float duration, float failureRate, float adOpenDelay, float adCloseDelay, EditorAdConfiguration.WatchFailureType failureType, Color backgroundColor, string name, int canvasSortOrder = 0)
	{
	}

	public void Show()
	{
	}

	private bool CloseButtonHit()
	{
		return false;
	}

	private void ShowAdSuccess()
	{
	}

	private void ShowAdFailure()
	{
	}

	private void CloseAd()
	{
	}

	private void Showing()
	{
	}
}

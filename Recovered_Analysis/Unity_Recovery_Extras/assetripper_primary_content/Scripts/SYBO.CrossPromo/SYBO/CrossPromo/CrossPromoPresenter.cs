using System;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.CrossPromo.Analytics;
using SYBO.CrossPromo.Data;
using SYBO.CrossPromo.Render;
using UnityEngine;

namespace SYBO.CrossPromo;

public class CrossPromoPresenter : MonoBehaviour
{
	[SerializeField]
	private StringReceiver _titleTextLayer;

	[SerializeField]
	private StringReceiver _descriptionTextLayer;

	[SerializeField]
	private StringReceiver _actionButtonTextLayer;

	[SerializeField]
	private RewardsReceiver _rewardsLayer;

	[SerializeField]
	private StringReceiver _errorLayer;

	[CompilerGenerated]
	private Action<bool> m_OnXPromoLoaded;

	[CompilerGenerated]
	private Action<bool> m_OnXPromoPlaying;

	[CompilerGenerated]
	private Action m_OnXPromoClosed;

	[CompilerGenerated]
	private Action<string> m_OnRendererError;

	[CompilerGenerated]
	private Action m_OnReachedPlayEnd;

	private Log _logger;

	private XPRendererBase _currentXpRenderer;

	private CrossPromoData _currentPopupData;

	private CrossPromoManager _manager;

	private Impression _currentImpression;

	private string _currentImpressionDeepLinkUrl;

	public bool IsCurrentRenderPlaying => false;

	public event Action<bool> OnXPromoLoaded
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

	public event Action<bool> OnXPromoPlaying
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

	public event Action OnXPromoClosed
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

	public event Action<string> OnRendererError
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

	public event Action OnReachedPlayEnd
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

	public void Present<T>(Log logger, RendererData<T> rendererData, CrossPromoData xpData, CrossPromoManager manager) where T : UnityEngine.Object
	{
	}

	public void OnActionButtonClicked()
	{
	}

	public void TryPlayRenderer()
	{
	}

	public void TryPauseRenderer()
	{
	}

	public void MuteRenderer(bool muted)
	{
	}

	private string GetImpressionDeepLinkUrl()
	{
		return null;
	}

	private void InitAdditionalLayers()
	{
	}

	private void OnDisable()
	{
	}

	private void CurrentRendererLoaded()
	{
	}

	private void CurrentRendererPlaying(bool isPlaying)
	{
	}

	private void CurrentRendererError(string error)
	{
	}

	private void CurrentRendererFinishedPlay()
	{
	}

	private XpRenderer<T> FindRenderer<T>() where T : UnityEngine.Object
	{
		return null;
	}
}

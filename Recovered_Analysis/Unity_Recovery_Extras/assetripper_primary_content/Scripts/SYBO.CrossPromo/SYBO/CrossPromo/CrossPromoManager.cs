using System;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.CrossPromo.Analytics;
using SYBO.HTTP;
using SYBO.Singletons;
using UnityEngine.Scripting;

namespace SYBO.CrossPromo;

public class CrossPromoManager : Singleton<CrossPromoManager>
{
	[CompilerGenerated]
	private Action<Impression> OnXPImpression;

	[CompilerGenerated]
	private Action<Impression> OnXPClick;

	[CompilerGenerated]
	private Action<Impression> OnXPComplete;

	[CompilerGenerated]
	private Action OnXPromoOpen;

	[CompilerGenerated]
	private Action OnXPromoClosed;

	[CompilerGenerated]
	private Action<bool> OnXPromoPlaying;

	private Log _logger;

	private readonly AnalyticsLayer _analytics;

	private CrossPromoPresenter _templatePopupPrefab;

	private CrossPromoPresenter _popupInstance;

	private IHttpRequester _httpRequester;

	private bool IsXPromoVisible { set; }

	[Preserve]
	public CrossPromoManager()
	{
	}

	public override void InitializeForEditor()
	{
	}

	public override void Initialize()
	{
	}

	public void Init(Log logger, IHttpRequester requester)
	{
	}

	internal void OnCrossPromoImpression(Impression impression, string attributionURL)
	{
	}

	internal void OnCrossPromoClick(Impression impression)
	{
	}

	internal void OnCrossPromoClosed()
	{
	}

	internal void OnXPRendererPlaying(bool isPlaying)
	{
	}

	internal string EmbedImpressionInUrl(string deepLinkUrl, Impression impression)
	{
		return null;
	}

	private void CheckDeepLinkUrl(string deepLinkUrl)
	{
	}

	private void PostViewAttribution(string url)
	{
	}
}

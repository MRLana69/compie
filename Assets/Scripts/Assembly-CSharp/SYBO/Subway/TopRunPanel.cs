using System.Collections.Generic;
using SYBO.Auth.Meta;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class TopRunPanel : TabbedPanel, IRecycleScrollingProvider
	{
		private const string WeekKey = "ui.toprun.week";

		[SerializeField]
		private TopRunHeader _topRunHeader;

		[SerializeField]
		private GameObject _topRunWidgets;

		[SerializeField]
		private GameObject _weekFinishedGroup;

		[SerializeField]
		private GameObject _topRunInternetConnectionInfoGroup;

		[SerializeField]
		private GameObject _topRunInternetConnectingOverlay;

		[SerializeField]
		private GameObject _topRunInternetDisconnectedOverlay;

		[SerializeField]
		private UIRecycleScrolling _recycleScrolling;

		[SerializeField]
		private TopRunBracketVisuals _bracketVisuals;

		[SerializeField]
		private RectTransform _infoTooltipAnchor;

		[SerializeField]
		private RectTransform _tooltipContainer;

		[SerializeField]
		private TopRunScoreWidget _meScoreWidget;

		[SerializeField]
		private UIElementSpawner _uiElementSpawner;

		[SerializeField]
		private RectTransform _frozenMeWidgetRoot;

		[SerializeField]
		private ScrollListFrozenElement _scrollListFrozenElement;

		[SerializeField]
		private ScrollListSnapping _scrollListSnapping;

		[SerializeField]
		private VerticalLayoutGroup _listLayout;

		[SerializeField]
		private ConnectSocialProviderWidget _facebookWidget;

		[SerializeField]
		private ConnectSocialProviderWidget _facebookWidgetNoReward;

		private bool _updateDataOnEnable;

		private bool _didAutoScroll;

		private bool _hasPendingOpenSequence;

		private bool _socialProviderStatusChanged;

		private bool _isRefreshingTopRun;

		private int _mePlayerIndex;

		private TopRunScoreWidget _frozenMeScoreWidget;

		private Slice _parentSlice;

		private Dictionary<string, TopRunBracketWidget> _brackets;

		private TopRunGroup _lastDisplayedTopRun;

		private TopRunScoreWidget _lastUsedMeWidget;

		private TopRunGroup ActiveTopRun => null;

		private void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void HandleViewFullyShown()
		{
		}

		private void DoOpenSequence()
		{
		}

		private void AutoScrollToMe()
		{
		}

		public void UpdateWhenEnabled()
		{
		}

		private void UpdateTopRun()
		{
		}

		private void ShowNoConnection()
		{
		}

		private void ShowRefreshing()
		{
		}

		public void RefreshFacebookWidget()
		{
		}

		private void HandleProviderStatusChanged(AuthProvider provider)
		{
		}

		private void HandleAllProviderStatusChanged()
		{
		}

		public void HandleTopRunInternetReconnect()
		{
		}

		private void TryRefreshTopRun(bool forceUpdate)
		{
		}

		private void HandleTopRunStatusChanged()
		{
		}

		private void HandleOnDoneRefreshingTopRun()
		{
		}

		private void ShowTopRun()
		{
		}

		private void RefreshTopRunList()
		{
		}

		private void Update()
		{
		}

		private void EnsureLayoutsReady()
		{
		}

		private void BuildBrackets()
		{
		}

		private void BuildBracket(string bracketId)
		{
		}

		public int GetNumberOfChildren(UIRecycleScrolling scrolling)
		{
			return 0;
		}

		public Transform GetElementParent(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public UIRecycleScrollingElement GetElementPrefab(UIRecycleScrolling scrolling, int index)
		{
			return null;
		}

		public void BuildElement(UIRecycleScrollingElement element, int index)
		{
		}

		private void HandleOnMedalClicked(TournamentMetaPlayer player, RectTransform rectTransform)
		{
		}

		private void HandleMultiplierClicked(TournamentMetaPlayer player, RectTransform rectTransform)
		{
		}

		public void ShowTopRunInfoTooltip()
		{
		}

		private TopRunBracketWidget GetBracketForPlayer(TournamentMetaPlayer metaPlayer)
		{
			return null;
		}

		private RectTransform GetPlayerSlotTransform(int index)
		{
			return null;
		}

		private void InitializeFrozenMeScore()
		{
		}

		private void FindPlayerIndex()
		{
		}
	}
}

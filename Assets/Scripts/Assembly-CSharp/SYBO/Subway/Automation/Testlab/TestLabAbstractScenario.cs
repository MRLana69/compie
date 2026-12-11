using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Components.UI;
using SYBO.Subway.Analytics;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public abstract class TestLabAbstractScenario : MonoBehaviour
	{
		protected TestLabScenarioResults _scenarioResults;

		private Dictionary<string, Stopwatch> _stopwatches;

		private Dictionary<string, FrameWatch> _frameWatches;

		private List<FrameWatch> _frameWatchesList;

		[SerializeField]
		protected RouteConfig _config;

		private TaskCompletionSource<bool> _navigationCompletionSource;

		private string _navigationCompletionParameter;

		public abstract string Key { get; }

		private void Awake()
		{
		}

		public Task Execute(TestLabScenarioResults testLabScenarioResults, CancellationToken ct)
		{
			return null;
		}

		protected void SampleBootstrapSteps()
		{
		}

		protected void SampleAnalyticsEvents()
		{
		}

		protected Task WaitForBootstrapAndMainMenu()
		{
			return null;
		}

		protected Task WaitForRunCompleted(string identifier, bool disable3DRendering, int duration)
		{
			return null;
		}

		private void OnAnalyticsEvent(AnalyticsDataEvent evt)
		{
		}

		private void OnBootstrapItemStarted(string item)
		{
		}

		private void OnBootstrapItemCompleted(string item)
		{
		}

		protected void SampleTravelToCity()
		{
		}

		private void OnTravelToCityStart(string cityID)
		{
		}

		private void OnTravelToCityEnd(string cityID)
		{
		}

		protected void ClearStorage()
		{
		}

		protected void BeginSample(string key)
		{
		}

		protected void EndSample(string key)
		{
		}

		protected void BeginAverageFPSSample(string key)
		{
		}

		protected void TrackMarker(string key)
		{
		}

		protected void EndAverageFPSSample(string key)
		{
		}

		private void Update()
		{
		}

		protected abstract Task OnExecute(CancellationToken ct);

		protected Task SceneLoaded(string name)
		{
			return null;
		}

		protected Task SliceShown(string name)
		{
			return null;
		}

		protected Task EndRunFeedbackDone()
		{
			return null;
		}

		protected Task ViewConfigShown(string name)
		{
			return null;
		}

		private void OnNavigationDone(NavigationContext navigationContext)
		{
		}

		protected Task SkipAgeGate()
		{
			return null;
		}

		protected Task SkipConsent()
		{
			return null;
		}

		protected Task SkipDataHandling()
		{
			return null;
		}

		protected Task StartRun()
		{
			return null;
		}

		protected Task HighscoreTapToContinue()
		{
			return null;
		}

		protected Task QuitEndRun()
		{
			return null;
		}

		protected Task TravelToCity(string cityId)
		{
			return null;
		}

		protected Task SelectDestinationCity()
		{
			return null;
		}

		private void OnTravelDone(string cityID)
		{
		}

		protected Task ForceClickWatchReviveAd()
		{
			return null;
		}
	}
}

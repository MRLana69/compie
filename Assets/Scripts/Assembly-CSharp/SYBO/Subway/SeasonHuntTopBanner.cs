using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTopBanner : MonoBehaviour
	{
		[SerializeField]
		private GameObject _cityTextParent;

		[SerializeField]
		private TextMeshProLocalized _currentCityText;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private GameObject _timerExpiredParent;

		[SerializeField]
		private SeasonHuntProgressWidget _progressWidget;

		[SerializeField]
		private SeasonHuntColorReceiver[] _colorReceivers;

		private SeasonHunt _currentSeasonHunt;

		private CitiesManager CityController => null;

		public SeasonHuntProgressWidget ProgressWidget => null;

		public void SetData(SeasonHunt seasonHunt)
		{
		}

		public void Refresh()
		{
		}

		public void ShowExpired()
		{
		}

		public void UpdateTimer()
		{
		}

		private void ShowCity()
		{
		}
	}
}

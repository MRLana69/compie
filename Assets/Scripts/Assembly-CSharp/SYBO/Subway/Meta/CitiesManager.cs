using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class CitiesManager
	{
		public Action<MapCity, MapCity> OnFeaturedCityChanged;

		public Action<MapCity> OnCurrentSelectedCityChanged;

		public Action<MapCity> OnCityOwnedStateChanged;

		public Action OnActiveCitiesChanged;

		private readonly List<MapCity> ActiveCities;

		public MapCity FallbackBundledCity => null;

		public MapCity FeaturedCity { get; set; }

		public TimeSlotData FeaturedCityTimeSlot { get; set; }

		public MapCity CurrentSelectedCity => null;

		public string SelectedCityId { get; private set; }

		public bool ShouldShowNewFeaturedCityPopup => false;

		public void Initialize()
		{
		}

		private void HandleOnGameDataProcessed()
		{
		}

		private void HandleOnProfileLoaded(ProfileModel model)
		{
		}

		public void RefreshCityStates()
		{
		}

		public string GetFeaturedOrBuiltIn()
		{
			return null;
		}

		public void FlagFeaturedCityPopupAsShown()
		{
		}

		private void Setup()
		{
		}

		private void DetermineCurrentlyFeaturedCity()
		{
		}

		private void RefreshActiveCities()
		{
		}

		public List<MapCity> GetCities()
		{
			return null;
		}

		public MapCity GetCity(string ID)
		{
			return null;
		}

		public MapCity GetCurrentFallbackCity()
		{
			return null;
		}

		public void SetCurrentSelectedCity(string ID)
		{
		}

		protected void SetFeaturedCity(FeatureCityData featureData)
		{
		}

		public void SetCityPermanentlyOwned(MapCity mapCity)
		{
		}

		public void SetCityTemporarilyOwned(MapCity mapCity)
		{
		}
	}
}

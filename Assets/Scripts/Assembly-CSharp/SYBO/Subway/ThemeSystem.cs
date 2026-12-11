using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using SYBO.Subway.Analytics;

namespace SYBO.Subway
{
	public class ThemeSystem
	{
		private static ThemeSystem _instance;

		[CompilerGenerated]
		private Action<ThemeConfig> m_OnThemeConfigLoaded;

		[CompilerGenerated]
		private Action<string> m_OnSequenceStarted;

		[CompilerGenerated]
		private Action<string> m_OnSequenceDone;

		private RouteGenerationSystem _routeGenerationSystem;

		private ThemeSettings _settings;

		private ThemeSystemSequence _loadingSequence;

		private ThemeLoading _currentLoadStep;

		private Stopwatch _loadingWatch;

		private string _targetCity;

		private CityTravelDataEvent _travelDataEvent;

		public static ThemeSystem Instance => null;

		public string CurrentCity { get; private set; }

		public ThemeConfig Theme { get; private set; }

		public bool IsRouteReady { get; private set; }

		public event Action<ThemeConfig> OnThemeConfigLoaded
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

		public event Action<string> OnSequenceStarted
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

		public event Action<string> OnSequenceDone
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

		public void Initialize()
		{
		}

		public string GetFeaturedOrBuiltInCityID()
		{
			return null;
		}

		public string GetBuiltInCityId()
		{
			return null;
		}

		private string GetFeaturedCityId()
		{
			return null;
		}

		public void NotifyThemeLoaded(ThemeConfig config)
		{
		}

		public void NotifyOnRouteGenerated()
		{
		}

		private void TryToLoad(string cityID, bool generate = false)
		{
		}

		private void OnSequenceCompleted()
		{
		}

		public void LoadFeaturedOrBuiltInCity()
		{
		}

		public void WaitForNewRoute()
		{
		}

		private void OnRouteGenerated()
		{
		}

		public void GenerateRoute()
		{
		}

		public void TravelTo(string cityID)
		{
		}

		public float GetLoadingProgress()
		{
			return 0f;
		}

		public bool HasTravelled()
		{
			return false;
		}

		private bool IsInCity(string id)
		{
			return false;
		}

		public string GetCityIconId(string cityId)
		{
			return null;
		}
	}
}

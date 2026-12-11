using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities;
using SYBO.Components.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Pickups;
using SYBO.Subway.Routes.Builders;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public class RouteManager : SingletonMonoBehaviour<RouteManager>
	{
		public enum ValueResetEvent
		{
			AppStart = 0,
			GameStart = 1,
			RunRevive = 2
		}

		public class CharacterChunks
		{
			public string PreviousChunkReportedName;

			public RouteChunk Current;

			public RouteChunk Next;

			public void Reset()
			{
			}

			public bool Contains(RouteChunk chunk)
			{
				return false;
			}
		}

		[Serializable]
		public class AlternateRouteConfig
		{
			public AlternateRoute Route;

			public bool Enabled;

			public int Weight;
		}

		private class WeightedAlternateRouteConfig : WeightedObject<AlternateRouteConfig>
		{
			public WeightedAlternateRouteConfig(AlternateRouteConfig routeConfig, int weight)
			{
			}
		}

		public class RouteCreatedEventArgs : EventArgs
		{
			public readonly Route Route;

			public RouteCreatedEventArgs(Route route)
			{
			}
		}

		public class RouteTransitionEventArgs : EventArgs
		{
			public readonly Route CurrentRoute;

			public readonly Route TransitionRoute;

			public readonly RouteType TransitionRouteType;

			public bool ExistsTransitionRoute => false;

			public RouteTransitionEventArgs(Route currentRoute, RouteType transitionRouteType, Route transitionRoute)
			{
			}

			public override string ToString()
			{
				return null;
			}
		}

		public class CharacterRouteChangedEventArgs : EventArgs
		{
			private Route _fromRoute;

			private Route _toRoute;

			public Route FromRoute => null;

			public bool HasFromRoute => false;

			public Route ToRoute => null;

			public CharacterRouteChangedEventArgs(Route fromRoute, Route toRoute)
			{
			}

			public override string ToString()
			{
				return null;
			}
		}

		private const string RoutePoolName = "Routes";

		public const int RouteBuilderHeight = 90;

		public const int FirstRouteStartPosZ = 0;

		public static string PrefabPath;

		[SerializeField]
		private Route _defaultRoute;

		[SerializeField]
		private int _alternateRouteFirstOfferTime;

		[SerializeField]
		private int _alternateRouteRepeatedOfferDelay;

		[SerializeField]
		private int _alternateRouteRepeatedOfferDelayIncrement;

		[SerializeField]
		private bool _limitAlternateOfferToHeadstart;

		[SerializeField]
		private ValueResetEvent _alternateRouteOfferDelayResetEvent;

		[SerializeField]
		private List<AlternateRouteConfig> _alternateRouteConfigs;

		[SerializeField]
		private Route _benchmarkRoute;

		[SerializeField]
		private RouteManagerConfigurationSO _routeManagerConfiguration;

		private Game _game;

		private Character _character;

		private Route _mainRoute;

		private Route _characterRoute;

		private CharacterChunks _characterChunksNear;

		private RouteCollection _routeCollection;

		private Vector3 _originGamePosition;

		private WeightRandomizedOrderedContainter<WeightedAlternateRouteConfig, AlternateRouteConfig> _alternateRouteConfigsEnabled;

		private float _timeInDefaultRoute;

		private float _alternateRouteRepeatedOfferDelayIncremented;

		private float _alternateRouteOfferDefaultRouteTimeNext;

		private bool _isWaitingForRouteChoice;

		private float _requiredOfferGamePositionZBeforeRouteOffer;

		private List<PickupSpawnPoint> _spawnPoints;

		[CompilerGenerated]
		private EventHandler<RouteCreatedEventArgs> m_OnRouteCreated;

		[CompilerGenerated]
		private EventHandler<CharacterRouteChangedEventArgs> m_OnCharacterRouteChanged;

		[CompilerGenerated]
		private EventHandler<RouteTransitionEventArgs> m_OnRouteTransitionStarted;

		public Route DefaultRoute => null;

		public static bool UseBenchmarkRoute { private get; set; }

		private bool IsPaused => false;

		public ICollection<Route> Routes => null;

		public Route MainRoute
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public Route CharacterRoute => null;

		public CharacterChunks CharacterChunksNear => null;

		public bool IsCharacterInAnyRoute => false;

		public float TimeInDefaultRoute => 0f;

		private float AlternateRouteOfferDefaultRouteTimeNext
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public event EventHandler<RouteCreatedEventArgs> OnRouteCreated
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

		public event EventHandler<CharacterRouteChangedEventArgs> OnCharacterRouteChanged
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

		public event EventHandler<RouteTransitionEventArgs> OnRouteTransitionStarted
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

		protected override void SubclassInitialize()
		{
		}

		private void FilterAlternateRouteConfigs(IList<RouteType> allowedRouteTypes = null)
		{
		}

		public void Reset()
		{
		}

		private void Update()
		{
		}

		public bool IsModifierAllowedInCurrentRoute(CharacterModifier characterModifier)
		{
			return false;
		}

		public float GetRoutePositionOffsetY(RouteHeight routeHeight)
		{
			return 0f;
		}

		private void UpdateRoutes(float characterGamePositionZ)
		{
		}

		private void UpdateCharacterRoute()
		{
		}

		private void UpdateCharacterNearChunks(CharacterChunks charChunks, Vector3 characterGamePosition, Route charRoute)
		{
		}

		private void ChangeCharacterRoute(Route route)
		{
		}

		private void ProcessCharacterRouteEnter(Route route, Route previousRoute)
		{
		}

		private void ProcessCharacterRouteExited(Route route, Route nextRoute)
		{
		}

		public Route GetRoutePrefab(RouteType routeType)
		{
			return null;
		}

		private Route FindAlternateRoute(Predicate<Route> predicate)
		{
			return null;
		}

		public T GetRoutePrefab<T>() where T : Route
		{
			return null;
		}

		private Route CreateRoute(Route routePrefab, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, Vector3 originGamePosition, RouteType previousRouteType)
		{
			return null;
		}

		public Route CreateRoute(RouteType routeType, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, Vector3 originGamePosition)
		{
			return null;
		}

		public Route CreateRouteAndConnect(RouteType routeType, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, Route routeConnectTo)
		{
			return null;
		}

		private void CreateRouteTransition(RouteType transitionRouteType)
		{
		}

		public bool CanCreateRoute(RouteType routeType)
		{
			return false;
		}

		public bool CanCreateRoute<T>()
		{
			return false;
		}

		public void StartRouteTransition(Route targetRoute)
		{
		}

		private float ComputeDefaultRouteTimeUntilPosition(float gamePositionZ)
		{
			return 0f;
		}

		private void SetNextAlternateRouteOfferTimeFromGamePosition(float gamePositionZ)
		{
		}

		public RouteType EvaluateAlternateRouteOffer(float offerGamePositionZ)
		{
			return RouteType.None;
		}

		private void RaiseOnCharacterRouteChanged(object sender, CharacterRouteChangedEventArgs args)
		{
		}

		private void Route_OnDestructing(object sender, EventArgs args)
		{
		}

		private void Game_OnGameRevived()
		{
		}

		private void AlternateRouteBuilder_OnCompletedLayingSections(object sender, EventArgs args)
		{
		}

		private void AlternateRoute_CharacterEntrySkipped(object sender, Route.CharacterEntrySkippedEventArgs args)
		{
		}

		private void PickupManager_OnPickupSpawnPointRegistered(PickupSpawnPoint spawnPoint)
		{
		}

		private void PickupManager_OnPickupSpawnPointDeregistered(PickupSpawnPoint spawnPoint)
		{
		}

		private void PickupManager_OnPickupSpawned(object sender, PickupManager.PickupEventArgs args)
		{
		}
	}
}

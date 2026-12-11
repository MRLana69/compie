using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities;
using SYBO.Subway.Level;
using SYBO.Subway.Pickups;
using SYBO.Subway.Routes.Builders.Worker;
using SYBO.Subway.Themes;
using UnityEngine;

namespace SYBO.Subway.Routes.Builders
{
	[Serializable]
	public abstract class RouteBuilder
	{
		private struct BuildDirective
		{
			public readonly int GamePositionZ;

			public readonly bool IsApplicablePositionStrict;

			public readonly RouteSection Section;

			public readonly SectionSpawnMode SectionSpawnMode;

			public readonly ChunkBuildMode ChunkBuildMode;

			public bool HasSection => false;

			public BuildDirective(int gamePositionZ, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, bool isApplicablePositionStrict = true, RouteSection section = null)
			{
				GamePositionZ = 0;
				IsApplicablePositionStrict = false;
				Section = null;
				SectionSpawnMode = SectionSpawnMode.None;
				ChunkBuildMode = ChunkBuildMode.None;
			}

			public override string ToString()
			{
				return null;
			}
		}

		[Serializable]
		public class EnvironmentKindRepeatConfig
		{
			public EnvironmentKind EnvironmentKind;

			public int RepeatDistance;

			public void Validate()
			{
			}
		}

		[Serializable]
		public class TransitionSectionInfo
		{
			public RouteType TransitionRouteType;

			public RouteSection Section;
		}

		private class EnvironmentRangeWrapper
		{
			public EnvironmentKind EnvironmentKind;

			public float StartGamePositionZ;

			public float EndGamePositionZ;

			public EnvironmentRangeWrapper(EnvironmentKind kind, float startGamePositionZ, float endGamePositionZ)
			{
			}
		}

		private const int RouteChunksToBuildForEntry = 1;

		public const int CameraToBackgroundGameDistance = 1000;

		public const int DistanceToChunksSpawned = 2000;

		public const int DistanceToChunksBuildStart = 1200;

		public const int DistanceToChunksReady = 1100;

		public const int DistanceStartCleanupAfterCharacter = 170;

		public const int DistanceDoneCleanupAfterCharacter = 2000;

		public Action<Route, RouteSection, float> OnAddedSection;

		public Action<Route, RouteChunk, float> OnRouteChunkSpawned;

		public static Action<Route, RouteSection, float> OnGlobalAddedSection;

		[SerializeField]
		internal RouteHeight _routeHeight;

		[SerializeField]
		private bool _midSectionsCountLimited;

		[SerializeField]
		private int _midSectionsCountTarget;

		[SerializeField]
		protected List<TransitionSectionInfo> _startSectionPrefabs;

		[SerializeField]
		protected WeightRandomizedRouteSectionContainter _midSectionPrefabs;

		[SerializeField]
		private List<RouteSectionGroup> _midSectionGroupPrefabs;

		[SerializeField]
		protected List<TransitionSectionInfo> _endSectionPrefabs;

		[SerializeField]
		private int _minDistanceBetweenSectionRepeats;

		[SerializeField]
		internal RouteSection _fallbackSection;

		protected int _length;

		protected SectionSpawnMode _secionSpawnMode;

		protected ChunkBuildMode _chunkBuildMode;

		protected Route _route;

		protected Bounds _bounds;

		private List<RouteBuilder> _buildersAbove;

		private List<RouteBuilder> _buildersBelow;

		private RouteBuilder _builderForward;

		private List<RouteBuilder> _buildersOnSides;

		private PickupSpawnPoint _buildLimitingSpawnPoint;

		private List<RouteChunk> _chunks;

		private int _chunksBuiltCount;

		protected int _spawnedChunkCount;

		private RouteSection _lastSpawnedSection;

		private RouteBuildProgress _sectionLayingProgress;

		private int _midSectionCountUsed;

		protected RouteManager _routeManager;

		protected bool _stopped;

		private bool _completedSectionLayingThisUpdate;

		protected List<RouteChunk> _chunksSpawnedThisUpdate;

		protected List<RouteChunk> _chunksSpawnedDelayedBuild;

		protected List<IConstrainingRouteBuilder> _constrainingBuilders;

		protected LogicAssetsManager _logicAssetManager;

		protected ThemeManager _themeManager;

		protected Vector3 _originGamePosition;

		protected RouteSection _currentSection;

		private List<RouteSection> _sections;

		private List<BuildDirective> _buildDirectives;

		private RouteBuilderWorker _worker;

		private RouteChunk _lastBuiltChunk;

		private HashSet<Selector> _processedSelectors;

		private LinkedList<EnvironmentRangeWrapper> _environmentWrapperQueue;

		private EnvironmentKind _lastSpawnedEnvironmentKind;

		[CompilerGenerated]
		private EventHandler m_OnCompletedLayingSections;

		protected SyboRandom RandomGenerator { get; private set; }

		public RouteHeight RouteHeight => RouteHeight.None;

		public int SpawnedLeadingEdgeGamePositionZ => 0;

		public int SpawnedLeadingEdgeWorldPositionZ => 0;

		public int BuiltLeadingEdgeGamePositionZ => 0;

		public virtual int DistanceVisibleFromEntry => 0;

		public virtual int LastPositionVisibleFromEntry => 0;

		public SectionSpawnMode SectionSpawnMode => SectionSpawnMode.None;

		public ChunkBuildMode ChunkBuildMode => ChunkBuildMode.None;

		public Route Route => null;

		public Bounds Bounds => default;

		public bool IsDone => false;

		public bool IsDoneLayingSections => false;

		public RouteChunk FallbackRouteChunk => null;

		public RouteChunk LastChunk => null;

		private RouteSection LastSection => null;

		public List<RouteBuilder> BuildersAbove => null;

		public List<RouteBuilder> BuildersBelow => null;

		public RouteBuilder BuilderForward => null;

		public bool IsCleanedUp => false;

		public int SpawnedChunkCount => 0;

		protected RouteBuildProgress SectionLayingProgress => RouteBuildProgress.Start;

		public int MidSectionCountUsed => 0;

		public int SectionCountUsed { get; private set; }

		public bool ReadyToAddSection => false;

		public virtual EnvironmentKind DesiredEnvironmentKind { get; protected set; }

		private EnvironmentKind PreviousDesiredEnvironmentKind { get; set; }

		private List<RouteBuilder> BuildersOnSides => null;

		public List<IConstrainingRouteBuilder> ConstrainingBuilders => null;

		protected int DistanceBuilt { get; private set; }

		public event EventHandler OnCompletedLayingSections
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

		public RouteBuilder()
		{
		}

		public virtual void Initialize(RouteManager routeManager, Route route, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, RouteType previousRouteType, SyboRandom randomGenerator)
		{
		}

		private void InitializeSectionGroups()
		{
		}

		public virtual void Validate(Route route)
		{
		}

		public void SetBuildMode(SectionSpawnMode spawnMode, ChunkBuildMode chunkBuildMode)
		{
		}

		public void StopBuilding()
		{
		}

		public void EnqueueStartSection(RouteType fromRouteType, int positionZ)
		{
		}

		internal void EnqueueBuildDirective(int gamePositionZ, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, bool isApplicablePositionStict = true, RouteSection section = null)
		{
		}

		private float GetSectionMinEndGamePosition(RouteSection section)
		{
			return 0f;
		}

		public float GetLastSectionStartGamePosition()
		{
			return 0f;
		}

		public float GetLastSectionMinEndGamePosition()
		{
			return 0f;
		}

		public virtual void ConnectBuilder(RouteBuilder builderToConnect)
		{
		}

		public virtual void DisconnectBuilder(RouteBuilder builderToDisconnect)
		{
		}

		private void DisconnectAllBuilders()
		{
		}

		public IConstrainingRouteBuilder GetConstrainingBuilderAt(float gamePositionZ)
		{
			return null;
		}

		public virtual void UpdateBuilder(float characterGamePositionZ)
		{
		}

		private bool IsConstraintBlockingSpawningAt(int spawnedLeadingEdgeGamePositionZ)
		{
			return false;
		}

		private bool ProcessBuildDirectives(int spawnedLeadingEdgeGamePositionZ)
		{
			return false;
		}

		private void BuildChunks(float buildUntilGamePositionZ, ChunkBuildMode previouslySpawnedBuildMode = ChunkBuildMode.Normal, ChunkBuildMode thisUpdateSpawnedBuildMode = ChunkBuildMode.Normal)
		{
		}

		private void BuildChunk(RouteChunk chunk, ChunkBuildMode buildMode)
		{
		}

		private IEnumerator PerformSelectionAndActivationASync(RouteChunk chunk, ChunkBuildMode buildMode)
		{
			return null;
		}

		protected virtual EnvironmentKind EvalNextChunkDesiredEnvironment(RouteChunk spawnedChunk)
		{
			return null;
		}

		public virtual bool WillChangeEnvironment(int addedDistance)
		{
			return false;
		}

		private bool IsPositionWithinConnectedBuilder(Vector3 position)
		{
			return false;
		}

		public void RemoveChunk(RouteChunk chunk)
		{
		}

		public virtual void Destruct()
		{
		}

		private void CollectConstrainingBuilders()
		{
		}

		private void CollectConstrainingBuilders(ICollection<RouteBuilder> builders)
		{
		}

		private void CollectIfConstrainingBuilder(RouteBuilder builder)
		{
		}

		private void CalculateBounds()
		{
		}

		protected virtual bool CanSpawnSection(RouteSection section)
		{
			return false;
		}

		public bool CanSpawnChunk(RouteChunk chunk)
		{
			return false;
		}

		public void HideLogic(float fromGamePositionZ, float distance)
		{
		}

		protected bool IsStartPositionConstrained(int startPositionZ)
		{
			return false;
		}

		protected IConstrainingRouteBuilder GetBuilderConstrainingStartAt(int startPositionZ)
		{
			return null;
		}

		protected void SpawnNextChunk(RouteSection section)
		{
		}

		protected virtual RouteSection GetSectionPrefab(RouteBuildProgress progressState, RouteType transitionRouteType = RouteType.None)
		{
			return null;
		}

		protected virtual RouteSection GetTransitionSectionPrefab(List<TransitionSectionInfo> transitionSections, RouteType transitionRouteType)
		{
			return null;
		}

		protected RouteSection GetStartSectionPrefab(RouteType previousRouteType)
		{
			return null;
		}

		protected RouteSection GetEndSectionPrefab(RouteType nextRouteType)
		{
			return null;
		}

		protected RouteSection GetMidSectionPrefab()
		{
			return null;
		}

		protected virtual RouteSection GetNextSectionPrefab()
		{
			return null;
		}

		protected virtual void AddNextSection()
		{
		}

		protected RouteSection AddSection(RouteSection sectionPrefab)
		{
			return null;
		}

		public bool AddTransitionSectionTo(RouteType routeType, out RouteSection routeSection)
		{
			routeSection = null;
			return false;
		}

		private void IncrementSectionProgressState()
		{
		}

		private int GetProgressStateSectionCount(RouteBuildProgress progressState)
		{
			return 0;
		}

		protected RouteChunk SpawnRouteChunk(RouteChunk chunkPrefab)
		{
			return null;
		}

		private void SetChunkCrossReferences(RouteChunk previous, RouteChunk next)
		{
		}

		public RouteChunk GetChunkContainingPoint(Vector3 gamePosition)
		{
			return null;
		}

		protected void DespawnRouteChunk(RouteChunk chunk, bool instantDespawn)
		{
		}

		private IEnumerator DespawnRouteChunkASync(RouteChunk chunk)
		{
			return null;
		}

		protected void DespawnAllRouteChunks()
		{
		}

		protected void DespawnPassedChunks(float characterGamePositionZ)
		{
		}

		private bool CanDespawnPassedChunk(RouteChunk chunk, float characterGamePositionZ)
		{
			return false;
		}

		protected void DespawnUnbuiltChunks()
		{
		}

		protected void RemoveEmptySections()
		{
		}

		private IEnumerator PerformSelectionASync(RouteChunk chunk)
		{
			return null;
		}

		private IEnumerator RecursiveSelectionASync(List<Selector> selectors, List<GameObject> objectsToVisit, List<Selector> spawnPoints)
		{
			return null;
		}

		private void RouteBuilder_OnCompletedLayingSections(object sender, EventArgs args)
		{
		}

		private void RouteChunk_OnEnvironmentSegmentSpawned(EnvironmentKind spawnedKind, int gamePositionZ, Route route)
		{
		}

		public EnvironmentKind GetEnvironmentKindAt(float gamePositionZ)
		{
			return null;
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class RouteGenerationSystem : ScriptableObjectSystem
	{
		private const string ChunkPoolName = "Chunks";

		private const float DefaultPlaceDistance = 2000f;

		private const float DefaultSpawnDistance = 1800f;

		[SerializeField]
		private Vector3 _origin;

		[SerializeField]
		private Vector3 _startPos;

		[SerializeField]
		private float _worldResetDistance;

		[SerializeField]
		private RouteConfig _routeConfig;

		private Scheduler _scheduler;

		private SectionInstance _currentSection;

		private ConstraintPair _routeConstraints;

		private float _currentSectionRequestedZ;

		private List<SubwayChunk> _chunkSpawnQueue;

		private WorkerQueue.Task _spawnJob;

		private QuickPlayChunkManager _quickPlayChunk;

		private QuickPlaySectionConfigManager _quickPlaySection;

		private RunnerCoreThemeAdapter _currentThemeAdapter;

		private ThemeConfig _themeConfig;

		private SyboRandom _assetSpawnRandom;

		private float _observerPosition;

		private bool ShouldPlaceMoreChunks => false;

		private bool ShouldSpawnMoreChunks => false;

		public Vector3 Origin => default;

		public Vector3 StartPos { get; private set; }

		public float WorldResetDistance => 0f;

		public bool DidSpawnAllChunks => false;

		public RouteContext Context { get; }

		public bool IsWorking => false;

		public bool ShouldResetWorld { get; private set; }

		public override void Initialize()
		{
		}

		public Vector3 FindReviveSpot(Vector3 position)
		{
			return default;
		}

		public void PrepareTheme(ThemeConfig themeConfig)
		{
		}

		public void PrepareRoute(RouteConfig routeConfig = null)
		{
		}

		public void WorldReposition(float amount)
		{
		}

		public void UnloadTheme()
		{
		}

		private IEnumerator PreloadSpawnPools(List<Chunk> chunkPrefabs, int preloadAmount)
		{
			return null;
		}

		public void Process(Vector3 observerPosition)
		{
		}

		private IEnumerator SpawnChunks()
		{
			return null;
		}
	}
}

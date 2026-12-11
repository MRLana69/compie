using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SYBO.Common.Utilities;
using SYBO.Subway.Level;
using SYBO.Subway.Routes.Builders;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public class RouteSection : MonoBehaviour
	{
		[Serializable]
		public class RepeatConfiguration
		{
			[SerializeField]
			private int _sectionsBetweenRepeats;

			private int _remainingSectionsBetweenRepeats;

			[SerializeField]
			private int _distanceBetweenRepeats;

			private int _lastSpawnZPosition;

			[SerializeField]
			private List<RouteSection> _doNotSpawnAfter;

			public int RemainingSectionsBetweenRepeat => 0;

			public void Reset()
			{
			}

			public bool CanSpawnAtPositionZ(int posZ, int routeSpecificDistanceBetweenRepeats)
			{
				return false;
			}

			public bool CanSpawnAfter(RouteSection previousSection)
			{
				return false;
			}

			public void NotifySectionSpawn(int posZ, int maxLength)
			{
			}

			public void UpdateRepeatConfiguration()
			{
			}

			public void Validate(RouteSection mySection)
			{
			}
		}

		[SerializeField]
		private int _zMinimum;

		[SerializeField]
		private bool _zMaximumActive;

		[SerializeField]
		private int _zMaximum;

		[SerializeField]
		private int _minSpawnOrder;

		[SerializeField]
		private RepeatConfiguration _repeatConfiguration;

		[SerializeField]
		private bool _middleChunkCountLimited;

		[SerializeField]
		private int _middleChunkCountMin;

		[SerializeField]
		private int _middleChunkCountMax;

		[SerializeField]
		protected WeightRandomizedRouteChunkContainter _startChunks;

		[SerializeField]
		protected WeightRandomizedRouteChunkContainter _midChunks;

		[SerializeField]
		protected WeightRandomizedRouteChunkContainter _endChunks;

		[SerializeField]
		private List<EnvironmentKind> _limitedAllowedEnvironmentKinds;

		[SerializeField]
		private List<EnvironmentKind> _forcedEnvironmentKinds;

		[SerializeField]
		private int _lengthMin;

		[SerializeField]
		private int _lengthMax;

		private int _lengthMinPrev;

		private int _lengthMaxPrev;

		private int _middleChunkCountMinPrev;

		private int _middleChunkCountMaxPrev;

		private RouteBuildProgress _progressState;

		private WeightRandomizedRouteChunkContainter _filteredChunks;

		private int _midChunksCountUsed;

		private int _midChunksCountTarget;

		private RouteBuilder _builder;

		private List<RouteChunk> _pickedChunks;

		private ReadOnlyCollection<RouteChunk> _pickedChunksReadOnly;

		protected List<RouteChunk> _spawnedChunks;

		public List<EnvironmentKind> ForcedEnvironmentKinds => null;

		public bool IsDone => false;

		public int ZMinimum => 0;

		public int ZMaximum => 0;

		public bool ZMaximumActive => false;

		public int MinSpawnOrder => 0;

		public int LengthMin => 0;

		public int LengthMax => 0;

		public ReadOnlyCollection<RouteChunk> PickedChunks => null;

		public List<RouteChunk> SpawnedChunks => null;

		public WeightRandomizedRouteChunkContainter StartChunks => null;

		public WeightRandomizedRouteChunkContainter MidChunks => null;

		public WeightRandomizedRouteChunkContainter EndChunks => null;

		public int SpawnedChunkCount => 0;

		public void Reset(RouteBuilder builder)
		{
		}

		public bool SupportsEnvironment(EnvironmentKind envKind)
		{
			return false;
		}

		public RepeatConfiguration GetRepeatConfiguration()
		{
			return null;
		}

		public RouteChunk GetRandomMidChunk(SyboRandom random)
		{
			return null;
		}

		public RouteChunk GetNextChunk(RouteBuilder builder, SyboRandom random)
		{
			return null;
		}

		public void AddSpawnedChunk(RouteChunk chunk)
		{
		}

		public void RemoveSpawnedChunk(RouteChunk chunk)
		{
		}

		public RouteChunk GetSpawnedChunk(int index)
		{
			return null;
		}

		public bool HasChunk(RouteChunk chunk)
		{
			return false;
		}

		public IRouteTransitionTrigger GetTransitionTrigger()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		private bool CanSpawnChunk(RouteChunk chunk)
		{
			return false;
		}

		private void IncrementProgressState()
		{
		}

		private WeightRandomizedRouteChunkContainter GetProgressStateChunks(RouteBuildProgress progressState)
		{
			return null;
		}
	}
}

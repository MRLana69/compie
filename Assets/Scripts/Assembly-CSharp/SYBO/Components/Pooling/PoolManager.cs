using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace SYBO.Components.Pooling
{
	public static class PoolManager
	{
		private class PoolPriority
		{
			public int Priority;

			public bool IsSpawnPriority;

			public SpawnPool Pool;
		}

		private class PoolPriorityComparer : IComparer<PoolPriority>
		{
			public int Compare(PoolPriority x, PoolPriority y)
			{
				return 0;
			}
		}

		public static Action<Transform> OnObjectInstantiated;

		public static readonly SpawnPoolsDict Pools;

		private static bool _balancing;

		private static bool _balancingEnabled;

		private static bool _restartBalancing;

		private static bool _forceRestartBalancing;

		private static Action<float> _onProgress;

		public static int BalancingBudgetMS;

		private static List<PoolPriority> _priorities;

		private static PoolPriorityComparer _comparer;

		private static int _frameCount;

		private static Stopwatch _sw;

		private static Dictionary<string, PrefabPool> _prefabPoolLookup;

		private static Dictionary<int, PooledInstanceData> _pooledLookup;

		public static bool BalancingEnabled
		{
			set
			{
			}
		}

		public static bool Working => false;

		public static void TriggerPoolBalancing()
		{
		}

		public static void BeginBalancing(Action<float> onProgress = null)
		{
		}

		public static void StartClock()
		{
		}

		public static void StopClock()
		{
		}

		public static void RegisterInstance(PooledInstanceData instanceData)
		{
		}

		public static void UnregisterInstance(PooledInstanceData instanceData)
		{
		}

		public static PooledInstanceData GetInstanceData(Transform instance)
		{
			return null;
		}

		public static Transform Spawn(Transform prefab)
		{
			return null;
		}

		private static SpawnPool GetDefaultSpawnPool()
		{
			return null;
		}

		public static void Despawn(Transform instance)
		{
		}

		public static void DestroyIfInvalid(PrefabPool prefabPool)
		{
		}

		private static IEnumerator PoolBalancing()
		{
			return null;
		}

		private static int UpdatePriorityList()
		{
			return 0;
		}

		public static void AddPool(PrefabPool prefabPool)
		{
		}

		public static PrefabPool GetPrefabPool(Transform prefab)
		{
			return null;
		}

		public static bool PrefabPoolExists(Transform prefab)
		{
			return false;
		}

		public static void Remove(SpawnPool spawnPool)
		{
		}

		public static void Remove(PrefabPool prefabPool)
		{
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Pooling
{
	[Serializable]
	public class PrefabPool
	{
		private class Comparer : IComparer<PrefabPool>
		{
			int IComparer<PrefabPool>.Compare(PrefabPool x, PrefabPool y)
			{
				return 0;
			}
		}

		public Transform prefab;

		internal GameObject prefabGO;

		internal string prefabName;

		public int preloadAmount;

		public bool limitInstances;

		public int limitAmount;

		public bool limitFIFO;

		public bool cullDespawned;

		public int cullAbove;

		public SpawnPool spawnPool;

		[NonSerialized]
		public int maxActive;

		[NonSerialized]
		public int loadedOnDemand;

		private bool initialized;

		internal LinkedList<PooledInstanceData> _spawned;

		internal LinkedList<PooledInstanceData> _despawned;

		private static IComparer<PrefabPool> _comparer;

		public LinkedList<PooledInstanceData> spawned => null;

		public LinkedList<PooledInstanceData> despawned => null;

		public int totalCount => 0;

		public static IComparer<PrefabPool> comparer => null;

		public PrefabPool(Transform prefab)
		{
		}

		public PrefabPool()
		{
		}

		internal void inspectorInstanceConstructor()
		{
		}

		public bool IsInvalid()
		{
			return false;
		}

		internal void SelfDestruct()
		{
		}

		public void DestroyAllInstances()
		{
		}

		internal bool DespawnInstance(Transform xform)
		{
			return false;
		}

		internal bool DespawnInstance(Transform xform, bool sendEventMessage)
		{
			return false;
		}

		internal Transform SpawnInstance(Vector3 pos, Quaternion rot)
		{
			return null;
		}

		public Transform SpawnNew()
		{
			return null;
		}

		public Transform SpawnNew(Vector3 pos, Quaternion rot)
		{
			return null;
		}

		private void SetRecursively(Transform xform, int layer)
		{
		}

		internal void AddUnpooled(Transform inst, bool despawn)
		{
		}

		public bool Contains(Transform transform)
		{
			return false;
		}

		private void nameInstance(Transform instance)
		{
		}
	}
}

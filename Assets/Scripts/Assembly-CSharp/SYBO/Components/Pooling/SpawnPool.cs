using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Pooling
{
	public sealed class SpawnPool : MonoBehaviour, IList<Transform>, ICollection<Transform>, IEnumerable<Transform>, IEnumerable
	{
		[Serializable]
		public class PrefabPoolGroup
		{
			private class Comparer : IComparer<PrefabPoolGroup>
			{
				int IComparer<PrefabPoolGroup>.Compare(PrefabPoolGroup x, PrefabPoolGroup y)
				{
					return 0;
				}
			}

			public bool expandPrefabs;

			public string name;

			public List<PrefabPool> prefabPools;

			private static IComparer<PrefabPoolGroup> _comparer;

			public static IComparer<PrefabPoolGroup> comparer => null;
		}

		public delegate GameObject InstantiateDelegate(GameObject prefab, Vector3 pos, Quaternion rot);

		public delegate void DestroyDelegate(GameObject instance);

		public int spawnPriority;

		public int despawnPriority;

		public string poolName;

		public bool dontReparent;

		public bool dontActivateSpawned;

		public bool _dontDestroyOnLoad;

		public bool sendUnityEvents;

		public List<PrefabPoolGroup> _prefabPoolGroups;

		public Dictionary<object, bool> prefabsFoldOutStates;

		public float maxParticleDespawnTime;

		public PrefabsDict prefabs;

		public Dictionary<object, bool> _editorListItemStates;

		private List<PrefabPool> _prefabPools;

		public InstantiateDelegate instantiateDelegates;

		public DestroyDelegate destroyDelegates;

		public bool dontDestroyOnLoad
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Transform group { get; private set; }

		// C# has no syntax for parameterized property 'Item'.
		public Transform get_Item(int index)
		{
			return null;
		}

		public void set_Item(int index, Transform value)
		{
		}

		public int Count => 0;

		public int PrefabPoolCount => 0;

		public bool IsReadOnly => false;

		private void Awake()
		{
		}

		public int GetBalanceOperations()
		{
			return 0;
		}

		internal GameObject InstantiatePrefab(GameObject prefab, Vector3 pos, Quaternion rot)
		{
			return null;
		}

		internal void DestroyInstance(GameObject instance)
		{
		}

		private void OnDestroy()
		{
		}

		public void CreatePrefabPool(PrefabPool prefabPool)
		{
		}

		public void Add(Transform instance, string prefabName, bool despawn, bool parent)
		{
		}

		public void Add(Transform item)
		{
		}

		public void Remove(Transform item)
		{
		}

		public Transform Spawn(Transform prefab, Vector3 pos, Quaternion rot, Transform parent)
		{
			return null;
		}

		public Transform Spawn(Transform prefab, Vector3 pos, Quaternion rot)
		{
			return null;
		}

		public Transform Spawn(Transform prefab)
		{
			return null;
		}

		public T Spawn<T>(T prefab) where T : Component
		{
			return null;
		}

		public T Spawn<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent) where T : Component
		{
			return null;
		}

		public T Spawn<T>(T prefab, Transform parent) where T : Component
		{
			return null;
		}

		public Transform Spawn(Transform prefab, Transform parent)
		{
			return null;
		}

		public Transform Spawn(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
		{
			return null;
		}

		public Transform Spawn(GameObject prefab, Vector3 pos, Quaternion rot)
		{
			return null;
		}

		public Transform Spawn(GameObject prefab)
		{
			return null;
		}

		public Transform Spawn(GameObject prefab, Transform parent)
		{
			return null;
		}

		public Transform Spawn(string prefabName)
		{
			return null;
		}

		public Transform Spawn(string prefabName, Transform parent)
		{
			return null;
		}

		public Transform Spawn(string prefabName, Vector3 pos, Quaternion rot)
		{
			return null;
		}

		public Transform Spawn(string prefabName, Vector3 pos, Quaternion rot, Transform parent)
		{
			return null;
		}

		public AudioSource Spawn(AudioSource prefab, Vector3 pos, Quaternion rot)
		{
			return null;
		}

		public AudioSource Spawn(AudioSource prefab)
		{
			return null;
		}

		public AudioSource Spawn(AudioSource prefab, Transform parent)
		{
			return null;
		}

		public AudioSource Spawn(AudioSource prefab, Vector3 pos, Quaternion rot, Transform parent)
		{
			return null;
		}

		public void Despawn(Transform instance)
		{
		}

		[Obsolete]
		public void Despawn(Transform instance, Transform parent)
		{
		}

		public void Despawn(Transform instance, float seconds)
		{
		}

		[Obsolete]
		public void Despawn(Transform instance, float seconds, Transform parent)
		{
		}

		private IEnumerator DoDespawnAfterSeconds(Transform instance, float seconds)
		{
			return null;
		}

		public void DespawnAll()
		{
		}

		public bool IsSpawned(Transform instance)
		{
			return false;
		}

		public PrefabPool GetPrefabPool(Transform prefab)
		{
			return null;
		}

		public PrefabPool GetPrefabPool(GameObject prefab)
		{
			return null;
		}

		public Transform GetPrefab(Transform instance)
		{
			return null;
		}

		public GameObject GetPrefab(GameObject instance)
		{
			return null;
		}

		private IEnumerator ListForAudioStop(AudioSource src)
		{
			return null;
		}

		public void WipeSpawnPool()
		{
		}

		public override string ToString()
		{
			return null;
		}

		public bool Contains(Transform item)
		{
			return false;
		}

		public void CopyTo(Transform[] array, int arrayIndex)
		{
		}

		public IEnumerator<Transform> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Clear()
		{
		}

		public PrefabPool GetPrefabPool(int idx)
		{
			return null;
		}

		public void RemovePoolFor(string poolPrefabName)
		{
		}

		public int IndexOf(Transform item)
		{
			return 0;
		}

		public void Insert(int index, Transform item)
		{
		}

		public void RemoveAt(int index)
		{
		}

		bool ICollection<Transform>.Remove(Transform item)
		{
			return false;
		}
	}
}

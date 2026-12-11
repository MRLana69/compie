using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace SYBO.Subway.Placeholders.PrefabProviders
{
	public class MultiplePlaceholderPrefabProvider : PlaceholderPrefabProviderBase
	{
		[Serializable]
		public class GenericSpawnInfo
		{
			[SerializeField]
			public GameObject Target;

			[SerializeField]
			internal float Weight;

			[SerializeField]
			internal DeviceInfo.PerformanceLevel MinDevicePerformance;
		}

		private static Dictionary<GameObject, GameObject> _nonRepeatableToLastPrefabDict;

		[SerializeField]
		private bool _spawnWeighted;

		[SerializeField]
		private bool _spawnAll;

		[SerializeField]
		protected List<GenericSpawnInfo> _prefabList;

		private float _weightSum;

		private GameObject _lastSelectedObject;

		private List<GameObject> _nonRepeatablePrefabs;

		protected List<GenericSpawnInfo> _prefabPickingList;

		public ReadOnlyCollection<GenericSpawnInfo> PrefabList => null;

		internal override int PrefabCount => 0;

		protected override void Initialize()
		{
		}

		internal override void Evaluate()
		{
		}

		internal override Transform GetPrefab(int prefabIndex)
		{
			return null;
		}

		private void RecomputeWeightAndPickingList()
		{
		}

		protected virtual void RecomputePickingList()
		{
		}

		protected virtual bool NeedRecomputePickingList()
		{
			return false;
		}

		protected virtual bool CanPickPrefab(GameObject prefab)
		{
			return false;
		}

		private bool IsNonRepeatableSpawned(GameObject nonRepeatablePrefab)
		{
			return false;
		}

		private void RecomupteWeights()
		{
		}

		protected virtual GameObject SelectPrefab()
		{
			return null;
		}
	}
}

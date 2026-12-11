using System.Collections.Generic;
using SYBO.Subway.Level;
using SYBO.Subway.Placeholders.PrefabProviders;
using UnityEngine;

namespace SYBO.Subway.Placeholders
{
	[DisallowMultipleComponent]
	public class Placeholder : MonoBehaviour
	{
		protected Transform _transform;

		private bool _initialized;

		private List<TrackObject> _childTrackObjects;

		private IPlaceholderInitializer[] _initializers;

		public bool HasSpawnedInstances => false;

		protected virtual void Initialize()
		{
		}

		protected void InitializeCheck()
		{
		}

		protected virtual void OnValidate()
		{
		}

		public void GetSpawnedObjects(List<Selector> selectors)
		{
		}

		internal virtual GameObject SpawnInstance(Transform prefab)
		{
			return null;
		}

		protected virtual Transform InitializeSpawnedInstance(Transform objectTransform, string newName)
		{
			return null;
		}

		protected void GetTrackObjects_Cached(Transform t)
		{
		}

		protected void GetTrackObjects(Transform t, bool addRootTrackObject = true)
		{
		}

		internal virtual void SpawnInstances(PlaceholderPrefabProviderBase prefabProvider)
		{
		}

		internal void DespawnInstances()
		{
		}

		internal void Activate()
		{
		}

		internal void Deactivate()
		{
		}
	}
}

using System.Collections.Generic;
using SYBO.Subway.Level;
using SYBO.Subway.Placeholders.Lifecycles;
using SYBO.Subway.Placeholders.PrefabProviders;
using UnityEngine;

namespace SYBO.Subway.Placeholders
{
	public class SelectionPlaceholderLifecycle : PlaceholderLifecycle
	{
		[SerializeField]
		protected bool _spawnOnceOnStart;

		[SerializeField]
		private float _spawnProbability;

		[SerializeField]
		private bool _locatedInIntro;

		[SerializeField]
		private bool _dontSpawnInIntro;

		private Selector _selector;

		private TrackObject _trackObject;

		public bool SpawnOnceOnStart => false;

		public float SpawnProbability => 0f;

		protected override void Initialize()
		{
		}

		protected void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void SpawnInstances(bool spawnInChildrenLifecycles = false, bool spawningOnStart = false, bool locatedInIntro = false)
		{
		}

		protected virtual void SpawnInstances(PlaceholderPrefabProviderBase prefabProvider, bool spawnInChildrenLifecycles = false, bool spawningOnStart = false, bool locatedInIntro = false)
		{
		}

		protected virtual void GetSpawnedObjects(List<Selector> selectors)
		{
		}

		protected virtual void TrackObject_OnActivate()
		{
		}

		protected virtual void TrackObject_OnDeactivate()
		{
		}

		private void Selector_OnPerformingSelection(List<Selector> selectors)
		{
		}
	}
}

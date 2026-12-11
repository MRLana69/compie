using System.Collections;
using System.Collections.Generic;
using SYBO.Common.Utilities;
using SYBO.Common.Visuals;
using SYBO.Subway.Level;
using SYBO.Subway.Placeholders.PrefabProviders;
using UnityEngine;

namespace SYBO.Subway.Placeholders.Lifecycles
{
	public class ModelSelectionPlaceholderLifecycle : SelectionPlaceholderLifecycle
	{
		[SerializeField]
		private bool _combineModelsInstantly;

		private MeshContainer _meshContainer;

		private MeshFilter _meshFilter;

		private MeshRenderer _meshRenderer;

		private bool _usingCombinedMesh;

		private CombineableMeshGroup _spawnedCombineableMeshGroup;

		private bool _isCombiningMeshes;

		private IEnumerator _meshCombiningRoutine;

		private bool _spawnedOnceOnStart;

		protected override void Initialize()
		{
		}

		protected override void SpawnInstances(PlaceholderPrefabProviderBase prefabProvider, bool spawnInChildrenLifecycles = false, bool spawningOnceOnStart = false, bool locatedInIntro = false)
		{
		}

		private void CombineMeshes(IList<CombineableMesh> combineableMeshes)
		{
		}

		private IEnumerator CombineMeshesAsync(IList<CombineableMesh> combineableMeshes)
		{
			return null;
		}

		private void UpdateToCombinedMesh(ModelInfo combinedMeshes)
		{
		}

		protected override void GetSpawnedObjects(List<Selector> selectors)
		{
		}

		private void ReceiveCombinedMeshAndDespawn(ModelInfo combinedMeshes)
		{
		}

		protected override void DespawnInstances()
		{
		}

		private void OnValidate()
		{
		}
	}
}

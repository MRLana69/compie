using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Components.Pooling;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class ChunkBlockRenderer : MonoBehaviour
	{
		private struct MeshToCombine
		{
			public bool KeepLocalPosition;

			public MeshFilter MeshFilter;

			public MeshRenderer Renderer;

			public Transform Parent;
		}

		private class CombinedTransformChild
		{
			public MeshFilter Filter;

			public MeshRenderer Renderer;

			public Transform Transform;
		}

		private const int kMaxVertices = 20000;

		private Chunk _chunk;

		private SpawnPool _blockPool;

		[CompilerGenerated]
		private Action<BoundarySlotAssetType, Vector3> m_BoundarySpawned;

		private List<ThemedAsset> _spawnedAssets;

		private GameObject _combined;

		private Dictionary<Material, List<MeshToCombine>> _combinableCache;

		private List<CombinedTransformChild> _combinedTransformChildrenInUse;

		private List<CombinedTransformChild> _combinedTransformChildrenAvailable;

		public ConstraintPair Constraints { get; set; }

		public event Action<BoundarySlotAssetType, Vector3> BoundarySpawned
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

		public IEnumerator SpawnBlockAssets(RunnerCoreThemeAdapter theme, SpawnPool pool, int currentSpawn, SyboRandom random)
		{
			return null;
		}

		private void GenerateCombinableCache(ThemedAsset asset, Transform parent, bool keepLocalPosition, bool disableRenderer)
		{
		}

		private IEnumerator CombineMeshes(List<MeshToCombine> meshes, Material mat)
		{
			return null;
		}

		private void Bake(List<CombineInstance> combines, Material mat)
		{
		}

		public ThemedAsset SpawnAsset(ThemedAsset prefab, Vector3 localPosition, Transform parent)
		{
			return null;
		}

		public void CleanupBlockAssets()
		{
		}

		private void Awake()
		{
		}

		private void Chunk_OnDespawned(Chunk chunk)
		{
		}

		public void Initialize(Chunk chunk)
		{
		}

		private void DisableMeshCombinationContextMenu()
		{
		}
	}
}

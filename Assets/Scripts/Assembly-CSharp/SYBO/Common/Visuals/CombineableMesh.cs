using System.Collections;
using System.Collections.Generic;
using SYBO.Common.Utilities;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class CombineableMesh : MonoBehaviour
	{
		public const int CombineableMeshVertexLimit = 4000;

		[SerializeField]
		private bool _combineSubmeshesLowEndDevice;

		private bool _initialized;

		private Mesh _originalMesh;

		private MeshRenderer _meshRenderer;

		private MeshFilter _meshFilter;

		private MeshContainer _meshContainer;

		private bool _startedMeshCombining;

		public MeshRenderer MeshRenderer => null;

		public MeshFilter MeshFilter => null;

		public ObjectModelInfo MeshInfo => null;

		private void Awake()
		{
		}

		private void InitializeCheck()
		{
		}

		private void MergeSubmeshes()
		{
		}

		private IEnumerator CombineMeshesAsync(IList<CombineableMesh> combineableMeshes)
		{
			return null;
		}

		private void UpdateToCombinedMesh(ModelInfo combinedMesh)
		{
		}
	}
}

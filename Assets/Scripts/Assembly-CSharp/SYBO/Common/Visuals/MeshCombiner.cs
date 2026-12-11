using System.Collections.Generic;
using SYBO.Common.Utilities;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class MeshCombiner : MonoBehaviour
	{
		private const int MAX_MESH_VERTEX_COUNT = 65534;

		private const int MAX_BATCH_VERTEX_COUNT = 65534;

		private bool _initialized;

		private CombineableMesh[] combineableMeshes;

		private Transform _combinedMeshRootTransform;

		private int _combinedMeshesCount;

		private void Awake()
		{
		}

		private void InitializeCheck()
		{
		}

		public void CombineInactive()
		{
		}

		public void Combine()
		{
		}

		public void DestroyCombined()
		{
		}

		private void Combine(bool combineInactive)
		{
		}

		private void SortCombineableMeshes()
		{
		}

		private GameObject GetCombinedMeshGO()
		{
			return null;
		}

		private void Combine(GameObject combinedMeshAssignGO, IList<ObjectModelInfo> meshInfos)
		{
		}
	}
}

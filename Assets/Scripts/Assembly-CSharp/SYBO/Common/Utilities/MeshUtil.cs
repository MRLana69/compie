using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Common.Visuals;
using UnityEngine;

namespace SYBO.Common.Utilities
{
	public static class MeshUtil
	{
		public static IList<ObjectModelInfo> GetMeshInfos(IList<CombineableMesh> combineableMeshes)
		{
			return null;
		}

		public static IList<ObjectModelInfo> GetMeshInfos(IList<MeshRenderer> meshRenderers)
		{
			return null;
		}

		public static ModelInfo CombineMeshes(GameObject parentGO, IList<MeshRenderer> meshRenderers)
		{
			return null;
		}

		public static ModelInfo CombineMeshes(GameObject parentGO, IList<CombineableMesh> combineableMeshes)
		{
			return null;
		}

		public static ModelInfo CombineMeshes(GameObject parentGO, IList<ObjectModelInfo> meshInfos)
		{
			return null;
		}

		public static ModelInfo CombineMeshes(GameObject parentGO, bool combineInactive)
		{
			return null;
		}

		public static IEnumerator CombineMeshesAsync(GameObject parentGO, IList<ObjectModelInfo> meshInfos, Action<ModelInfo> meshReceiveCallback)
		{
			return null;
		}

		public static ModelInfo CombineMeshes(this GameObject go)
		{
			return null;
		}

		private static void MergeMeshInto(Mesh mesh, Material[] materials, Matrix4x4 transformMatrix, List<Vector3> cVertices, List<Vector3> cNormals, List<Color32> cColors, List<Vector2> cUV1s, List<Vector2> cUV2s, Dictionary<Material, List<int>> cSubMeshes)
		{
		}

		public static IEnumerator CombineMeshesAsync(GameObject parentGO, IList<ObjectModelInfo> meshInfos, Action<ModelInfo[]> meshReceiveCallback = null)
		{
			return null;
		}

		private static void MergeSubmeshInto(Mesh mesh, int submeshIndex, Matrix4x4 transformMatrix, List<Vector3> cVertices, List<Vector3> cNormals, List<Vector2> cUV1s, List<Vector2> cUV2s, List<int> cTriangles, Dictionary<int, int> oldToNewVertIDs)
		{
		}
	}
}

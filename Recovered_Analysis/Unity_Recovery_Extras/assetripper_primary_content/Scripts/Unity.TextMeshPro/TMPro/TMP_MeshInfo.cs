using System.Collections.Generic;
using UnityEngine;

namespace TMPro;

public struct TMP_MeshInfo
{
	private static readonly Color32 s_DefaultColor;

	private static readonly Vector3 s_DefaultNormal;

	private static readonly Vector4 s_DefaultTangent;

	private static readonly Bounds s_DefaultBounds;

	public Mesh mesh = null;

	public int vertexCount = 0;

	public Vector3[] vertices = null;

	public Vector3[] normals = null;

	public Vector4[] tangents = null;

	public Vector2[] uvs0 = null;

	public Vector2[] uvs2 = null;

	public Color32[] colors32 = null;

	public int[] triangles = null;

	public Material material = null;

	public TMP_MeshInfo(Mesh mesh, int size)
	{
	}

	public TMP_MeshInfo(Mesh mesh, int size, bool isVolumetric)
	{
	}

	public void ResizeMeshInfo(int size)
	{
	}

	public void ResizeMeshInfo(int size, bool isVolumetric)
	{
	}

	public void Clear()
	{
	}

	public void Clear(bool uploadChanges)
	{
	}

	public void ClearUnusedVertices()
	{
	}

	public void ClearUnusedVertices(int startIndex)
	{
	}

	public void ClearUnusedVertices(int startIndex, bool updateMesh)
	{
	}

	public void SortGeometry(VertexSortingOrder order)
	{
	}

	public void SortGeometry(IList<int> sortingOrder)
	{
	}

	public void SwapVertexData(int src, int dst)
	{
	}
}

using UnityEngine;

public static class RenderHelpers
{
	public static void RenderPrefab(GameObject prefab, Transform originTransform)
	{
	}

	public static void RenderPrefab(Camera camera, GameObject prefab, Transform originTransform, Vector3 offset, Quaternion rotation, Vector3 scale)
	{
	}

	public static void RenderMeshInPrefab(Camera camera, Renderer meshRenderer, GameObject prefab, Transform originTransform, Vector3 offset = default(Vector3))
	{
	}

	public static void RenderMeshInPrefab(Camera camera, Renderer meshRenderer, GameObject prefab, Transform originTransform, Vector3 offset, Quaternion rotation)
	{
	}

	public static void RenderMeshInPrefab(Camera camera, Renderer meshRenderer, GameObject prefab, Transform originTransform, Vector3 worldOffset, Quaternion worldRotation, Vector3 scale)
	{
	}

	public static void RenderMesh(Camera camera, Renderer meshRenderer, Matrix4x4 matrix)
	{
	}

	private static Mesh GetMesh(Renderer renderer)
	{
		return null;
	}
}

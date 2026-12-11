using System;
using System.Collections.Generic;

namespace UnityEngine.SceneManagement;

[Serializable]
public struct Scene
{
	[HideInInspector]
	[SerializeField]
	private int m_Handle;

	public int handle => 0;

	public string name => null;

	public bool isLoaded => false;

	public int rootCount => 0;

	private static bool IsValidInternal(int sceneHandle)
	{
		return false;
	}

	private static string GetNameInternal(int sceneHandle)
	{
		return null;
	}

	private static bool GetIsLoadedInternal(int sceneHandle)
	{
		return false;
	}

	private static int GetRootCountInternal(int sceneHandle)
	{
		return 0;
	}

	private static void GetRootGameObjectsInternal(int sceneHandle, object resultRootList)
	{
	}

	public bool IsValid()
	{
		return false;
	}

	public GameObject[] GetRootGameObjects()
	{
		return null;
	}

	public void GetRootGameObjects(List<GameObject> rootGameObjects)
	{
	}

	public static bool operator ==(Scene lhs, Scene rhs)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}
}

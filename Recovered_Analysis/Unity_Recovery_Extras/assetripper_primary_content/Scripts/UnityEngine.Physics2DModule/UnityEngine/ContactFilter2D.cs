using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[UnityEngine.Scripting.RequiredByNativeCode]
public struct ContactFilter2D
{
	public bool useTriggers;

	public bool useLayerMask;

	public bool useDepth;

	public bool useOutsideDepth;

	public bool useNormalAngle;

	public bool useOutsideNormalAngle;

	public LayerMask layerMask;

	public float minDepth;

	public float maxDepth;

	public float minNormalAngle;

	public float maxNormalAngle;

	private void CheckConsistency()
	{
	}

	public void SetLayerMask(LayerMask layerMask)
	{
	}

	public void SetDepth(float minDepth, float maxDepth)
	{
	}

	internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth)
	{
		return default;
	}

	private static void CheckConsistency_Injected(ref ContactFilter2D _unity_self)
	{
	}
}

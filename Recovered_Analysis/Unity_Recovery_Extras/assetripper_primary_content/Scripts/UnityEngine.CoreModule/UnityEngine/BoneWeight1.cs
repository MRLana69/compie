using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[UnityEngine.Scripting.UsedByNativeCode]
public struct BoneWeight1 : IEquatable<BoneWeight1>
{
	[SerializeField]
	private float m_Weight;

	[SerializeField]
	private int m_BoneIndex;

	public float weight => 0f;

	public int boneIndex => 0;

	public override bool Equals(object other)
	{
		return false;
	}

	public bool Equals(BoneWeight1 other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

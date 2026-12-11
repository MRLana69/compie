using System;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel;

[Serializable]
[UnityEngine.Scripting.UsedByNativeCode]
public struct GlyphValueRecord : IEquatable<GlyphValueRecord>
{
	[SerializeField]
	private float m_XPlacement;

	[SerializeField]
	private float m_YPlacement;

	[SerializeField]
	private float m_XAdvance;

	[SerializeField]
	private float m_YAdvance;

	public float xPlacement => 0f;

	public float yPlacement => 0f;

	public float xAdvance => 0f;

	public float yAdvance => 0f;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(GlyphValueRecord other)
	{
		return false;
	}
}

using System;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro;

[Serializable]
public struct TMP_GlyphValueRecord
{
	[SerializeField]
	internal float m_XPlacement = 0f;

	[SerializeField]
	internal float m_YPlacement = 0f;

	[SerializeField]
	internal float m_XAdvance = 0f;

	[SerializeField]
	internal float m_YAdvance = 0f;

	public float xPlacement
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float yPlacement
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float xAdvance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float yAdvance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public TMP_GlyphValueRecord(float xPlacement, float yPlacement, float xAdvance, float yAdvance)
	{
	}

	internal TMP_GlyphValueRecord(GlyphValueRecord_Legacy valueRecord)
	{
	}

	internal TMP_GlyphValueRecord(GlyphValueRecord valueRecord)
	{
	}

	public static TMP_GlyphValueRecord operator +(TMP_GlyphValueRecord a, TMP_GlyphValueRecord b)
	{
		return default;
	}
}

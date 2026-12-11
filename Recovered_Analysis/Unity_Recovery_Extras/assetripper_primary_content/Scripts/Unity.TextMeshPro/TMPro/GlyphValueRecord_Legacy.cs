using System;
using UnityEngine.TextCore.LowLevel;

namespace TMPro;

[Serializable]
public struct GlyphValueRecord_Legacy
{
	public float xPlacement = 0f;

	public float yPlacement = 0f;

	public float xAdvance = 0f;

	public float yAdvance = 0f;

	internal GlyphValueRecord_Legacy(GlyphValueRecord valueRecord)
	{
	}

	public static GlyphValueRecord_Legacy operator +(GlyphValueRecord_Legacy a, GlyphValueRecord_Legacy b)
	{
		return default;
	}
}

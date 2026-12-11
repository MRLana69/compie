using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;
using UnityEngine.TextCore.LowLevel;

namespace UnityEngine.TextCore;

[Serializable]
[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.UsedByNativeCode]
public class Glyph
{
	[SerializeField]
	private uint m_Index;

	[SerializeField]
	private GlyphMetrics m_Metrics;

	[SerializeField]
	private GlyphRect m_GlyphRect;

	[SerializeField]
	private float m_Scale;

	[SerializeField]
	private int m_AtlasIndex;

	public uint index
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public GlyphMetrics metrics
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public GlyphRect glyphRect
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float scale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int atlasIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Glyph()
	{
	}

	internal Glyph(GlyphMarshallingStruct glyphStruct)
	{
	}

	public Glyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
	{
	}
}

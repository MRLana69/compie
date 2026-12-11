using System;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro;

[Serializable]
public struct TMP_GlyphAdjustmentRecord
{
	[SerializeField]
	internal uint m_GlyphIndex = 0u;

	[SerializeField]
	internal TMP_GlyphValueRecord m_GlyphValueRecord = default;

	public uint glyphIndex
	{
		get
		{
			return 0u;
		}
		set
		{
		}
	}

	public TMP_GlyphValueRecord glyphValueRecord
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public TMP_GlyphAdjustmentRecord(uint glyphIndex, TMP_GlyphValueRecord glyphValueRecord)
	{
	}

	internal TMP_GlyphAdjustmentRecord(GlyphAdjustmentRecord adjustmentRecord)
	{
	}
}

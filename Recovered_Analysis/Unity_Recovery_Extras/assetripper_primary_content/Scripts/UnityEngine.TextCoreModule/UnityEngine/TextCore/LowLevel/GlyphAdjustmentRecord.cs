using System;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel;

[Serializable]
[UnityEngine.Scripting.UsedByNativeCode]
public struct GlyphAdjustmentRecord
{
	[SerializeField]
	private uint m_GlyphIndex;

	[SerializeField]
	private GlyphValueRecord m_GlyphValueRecord;

	public uint glyphIndex => 0u;

	public GlyphValueRecord glyphValueRecord => default;
}

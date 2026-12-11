using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel;

[UnityEngine.Scripting.UsedByNativeCode]
internal struct GlyphMarshallingStruct
{
	public uint index;

	public GlyphMetrics metrics;

	public GlyphRect glyphRect;

	public float scale;

	public int atlasIndex;
}

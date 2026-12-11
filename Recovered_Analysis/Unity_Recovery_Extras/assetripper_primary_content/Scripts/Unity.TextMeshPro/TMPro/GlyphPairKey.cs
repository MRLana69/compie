namespace TMPro;

public struct GlyphPairKey
{
	public uint firstGlyphIndex = 0u;

	public uint secondGlyphIndex = 0u;

	public uint key = 0u;

	public GlyphPairKey(uint firstGlyphIndex, uint secondGlyphIndex)
	{
	}

	internal GlyphPairKey(TMP_GlyphPairAdjustmentRecord record)
	{
	}
}

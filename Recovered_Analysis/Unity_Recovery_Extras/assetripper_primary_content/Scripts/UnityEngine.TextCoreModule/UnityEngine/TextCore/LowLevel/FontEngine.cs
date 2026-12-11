using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;

namespace UnityEngine.TextCore.LowLevel;

public sealed class FontEngine
{
	private static Glyph[] s_Glyphs;

	private static uint[] s_GlyphIndexes_MarshallingArray_A;

	private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_IN;

	private static GlyphMarshallingStruct[] s_GlyphMarshallingStruct_OUT;

	private static GlyphRect[] s_FreeGlyphRects;

	private static GlyphRect[] s_UsedGlyphRects;

	private static GlyphPairAdjustmentRecord[] s_PairAdjustmentRecords_MarshallingArray;

	private static Dictionary<uint, Glyph> s_GlyphLookupDictionary;

	public static FontEngineError InitializeFontEngine()
	{
		return FontEngineError.Success;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static int InitializeFontEngine_Internal()
	{
		return 0;
	}

	public static FontEngineError LoadFontFace(Font font, int pointSize)
	{
		return FontEngineError.Success;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static int LoadFontFace_With_Size_FromFont_Internal(Font font, int pointSize)
	{
		return 0;
	}

	public static FaceInfo GetFaceInfo()
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static int GetFaceInfo_Internal(ref FaceInfo faceInfo)
	{
		return 0;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal static uint GetGlyphIndex(uint unicode)
	{
		return 0u;
	}

	public static bool TryGetGlyphWithUnicodeValue(uint unicode, GlyphLoadFlags flags, out Glyph glyph)
	{
		glyph = null;
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static bool TryGetGlyphWithUnicodeValue_Internal(uint unicode, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct)
	{
		return false;
	}

	public static bool TryGetGlyphWithIndexValue(uint glyphIndex, GlyphLoadFlags flags, out Glyph glyph)
	{
		glyph = null;
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static bool TryGetGlyphWithIndexValue_Internal(uint glyphIndex, GlyphLoadFlags loadFlags, ref GlyphMarshallingStruct glyphStruct)
	{
		return false;
	}

	internal static bool TryAddGlyphToTexture(uint glyphIndex, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph glyph)
	{
		glyph = null;
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static bool TryAddGlyphToTexture_Internal(uint glyphIndex, int padding, GlyphPackingMode packingMode, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, out GlyphMarshallingStruct glyph)
	{
		glyph = default;
		return false;
	}

	internal static bool TryAddGlyphsToTexture(List<uint> glyphIndexes, int padding, GlyphPackingMode packingMode, List<GlyphRect> freeGlyphRects, List<GlyphRect> usedGlyphRects, GlyphRenderMode renderMode, Texture2D texture, out Glyph[] glyphs)
	{
		glyphs = null;
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static bool TryAddGlyphsToTexture_Internal(uint[] glyphIndex, int padding, GlyphPackingMode packingMode, [Out] GlyphRect[] freeGlyphRects, ref int freeGlyphRectCount, [Out] GlyphRect[] usedGlyphRects, ref int usedGlyphRectCount, GlyphRenderMode renderMode, Texture2D texture, [Out] GlyphMarshallingStruct[] glyphs, ref int glyphCount)
	{
		return false;
	}

	internal static GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentTable(uint[] glyphIndexes)
	{
		return null;
	}

	internal static GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentRecords(List<uint> glyphIndexes, out int recordCount)
	{
		recordCount = default;
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static int PopulatePairAdjustmentRecordMarshallingArray_from_GlyphIndexes(uint[] glyphIndexes, out int recordCount)
	{
		recordCount = default;
		return 0;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static int GetGlyphPairAdjustmentRecordsFromMarshallingArray([Out] GlyphPairAdjustmentRecord[] glyphPairAdjustmentRecords)
	{
		return 0;
	}

	private static void GenericListToMarshallingArray<T>(ref List<T> srcList, ref T[] dstArray)
	{
	}

	private static void SetMarshallingArraySize<T>(ref T[] marshallingArray, int recordCount)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	internal static void ResetAtlasTexture(Texture2D texture)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.UsedByNativeCode]
public sealed class TextGenerator : IDisposable
{
	internal IntPtr m_Ptr;

	private string m_LastString;

	private TextGenerationSettings m_LastSettings;

	private bool m_HasGenerated;

	private TextGenerationError m_LastValid;

	private readonly List<UIVertex> m_Verts;

	private readonly List<UICharInfo> m_Characters;

	private readonly List<UILineInfo> m_Lines;

	private bool m_CachedVerts;

	private bool m_CachedCharacters;

	private bool m_CachedLines;

	public int characterCountVisible => 0;

	public IList<UIVertex> verts => null;

	public IList<UICharInfo> characters => null;

	public IList<UILineInfo> lines => null;

	public Rect rectExtents => default;

	public int characterCount => 0;

	public int lineCount => 0;

	public TextGenerator()
	{
	}

	public TextGenerator(int initialCapacity)
	{
	}

	~TextGenerator()
	{
	}

	void IDisposable.Dispose()
	{
	}

	private TextGenerationSettings ValidatedSettings(TextGenerationSettings settings)
	{
		return default;
	}

	public void Invalidate()
	{
	}

	public void GetCharacters(List<UICharInfo> characters)
	{
	}

	public void GetLines(List<UILineInfo> lines)
	{
	}

	public void GetVertices(List<UIVertex> vertices)
	{
	}

	public float GetPreferredWidth(string str, TextGenerationSettings settings)
	{
		return 0f;
	}

	public float GetPreferredHeight(string str, TextGenerationSettings settings)
	{
		return 0f;
	}

	public bool PopulateWithErrors(string str, TextGenerationSettings settings, GameObject context)
	{
		return false;
	}

	public bool Populate(string str, TextGenerationSettings settings)
	{
		return false;
	}

	private TextGenerationError PopulateWithError(string str, TextGenerationSettings settings)
	{
		return TextGenerationError.None;
	}

	private TextGenerationError PopulateAlways(string str, TextGenerationSettings settings)
	{
		return TextGenerationError.None;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static IntPtr Internal_Create()
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.NativeMethod]
	private static void Internal_Destroy(IntPtr ptr)
	{
	}

	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error)
	{
		error = default;
		return false;
	}

	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, VerticalWrapMode verticalOverFlow, HorizontalWrapMode horizontalOverflow, bool updateBounds, TextAnchor anchor, Vector2 extents, Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, out TextGenerationError error)
	{
		error = default;
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private void GetVerticesInternal(object vertices)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private void GetCharactersInternal(object characters)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	private void GetLinesInternal(object lines)
	{
	}

	[SpecialName]
	private void get_rectExtents_Injected(out Rect ret)
	{
		ret = default;
	}

	private bool Populate_Internal_Injected(string str, Font font, ref Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error)
	{
		error = default;
		return false;
	}
}

using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public struct CharacterInfo
{
	public int index;

	[Obsolete]
	public Rect uv;

	[Obsolete]
	public Rect vert;

	[Obsolete]
	public float width;

	public int size;

	public FontStyle style;

	[Obsolete]
	public bool flipped;
}

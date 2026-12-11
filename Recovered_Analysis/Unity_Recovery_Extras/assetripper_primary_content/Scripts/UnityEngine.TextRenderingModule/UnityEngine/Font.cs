using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Font : Object
{
	public delegate void FontTextureRebuildCallback();

	[CompilerGenerated]
	private static Action<Font> m_textureRebuilt;

	[CompilerGenerated]
	private FontTextureRebuildCallback m_m_FontTextureRebuildCallback;

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string[] fontNames
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool dynamic => false;

	public int ascent => 0;

	public int fontSize => 0;

	public CharacterInfo[] characterInfo
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int lineHeight => 0;

	[Obsolete]
	public FontTextureRebuildCallback textureRebuildCallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static event Action<Font> textureRebuilt
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private event FontTextureRebuildCallback m_FontTextureRebuildCallback
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public Font()
	{
	}

	public Font(string name)
	{
	}

	private Font(string[] names, int size)
	{
	}

	public static Font CreateDynamicFontFromOSFont(string fontname, int size)
	{
		return null;
	}

	public static Font CreateDynamicFontFromOSFont(string[] fontnames, int size)
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void InvokeTextureRebuilt_Internal(Font font)
	{
	}

	public static int GetMaxVertsForString(string str)
	{
		return 0;
	}

	internal static Font GetDefault()
	{
		return null;
	}

	public bool HasCharacter(char c)
	{
		return false;
	}

	private bool HasCharacter(int c)
	{
		return false;
	}

	public static string[] GetOSInstalledFontNames()
	{
		return null;
	}

	public static string[] GetPathsToOSFonts()
	{
		return null;
	}

	private static void Internal_CreateFont([UnityEngine.Writable] Font self, string name)
	{
	}

	private static void Internal_CreateFontFromPath([UnityEngine.Writable] Font self, string fontPath)
	{
	}

	private static void Internal_CreateDynamicFont([UnityEngine.Writable] Font self, string[] _names, int size)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool GetCharacterInfo(char ch, out CharacterInfo info, int size, FontStyle style)
	{
		info = default;
		return false;
	}

	[ExcludeFromDocs]
	public bool GetCharacterInfo(char ch, out CharacterInfo info, int size)
	{
		info = default;
		return false;
	}

	[ExcludeFromDocs]
	public bool GetCharacterInfo(char ch, out CharacterInfo info)
	{
		info = default;
		return false;
	}

	public void RequestCharactersInTexture(string characters, int size, FontStyle style)
	{
	}

	[ExcludeFromDocs]
	public void RequestCharactersInTexture(string characters, int size)
	{
	}

	[ExcludeFromDocs]
	public void RequestCharactersInTexture(string characters)
	{
	}
}

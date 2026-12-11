using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Canvas : Behaviour
{
	public delegate void WillRenderCanvases();

	[CompilerGenerated]
	private static WillRenderCanvases m_preWillRenderCanvases;

	[CompilerGenerated]
	private static WillRenderCanvases m_willRenderCanvases;

	public RenderMode renderMode
	{
		get
		{
			return RenderMode.ScreenSpaceOverlay;
		}
		set
		{
		}
	}

	public bool isRootCanvas => false;

	public Rect pixelRect => default;

	public float scaleFactor
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float referencePixelsPerUnit
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool overridePixelPerfect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool pixelPerfect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float planeDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int renderOrder => 0;

	public bool overrideSorting
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int sortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int targetDisplay
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int sortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int cachedSortingLayerValue => 0;

	public AdditionalCanvasShaderChannels additionalShaderChannels
	{
		get
		{
			return AdditionalCanvasShaderChannels.None;
		}
		set
		{
		}
	}

	public string sortingLayerName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Canvas rootCanvas => null;

	public Vector2 renderingDisplaySize => default;

	[UnityEngine.Bindings.NativeProperty]
	public Camera worldCamera
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public float normalizedSortingGridSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	[Obsolete]
	public int sortingGridNormalizedSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static event WillRenderCanvases preWillRenderCanvases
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

	public static event WillRenderCanvases willRenderCanvases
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

	[UnityEngine.Bindings.FreeFunction]
	[Obsolete]
	public static Material GetDefaultCanvasTextMaterial()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static Material GetDefaultCanvasMaterial()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static Material GetETC1SupportedCanvasMaterial()
	{
		return null;
	}

	internal void UpdateCanvasRectTransform(bool alignWithCamera)
	{
	}

	public static void ForceUpdateCanvases()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void SendPreWillRenderCanvases()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void SendWillRenderCanvases()
	{
	}

	[SpecialName]
	private void get_pixelRect_Injected(out Rect ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_renderingDisplaySize_Injected(out Vector2 ret)
	{
		ret = default;
	}
}

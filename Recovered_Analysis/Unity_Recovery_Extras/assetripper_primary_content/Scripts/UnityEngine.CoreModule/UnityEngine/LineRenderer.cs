using System;
using System.Runtime.CompilerServices;

namespace UnityEngine;

public sealed class LineRenderer : Renderer
{
	public Color startColor
	{
		set
		{
		}
	}

	public Color endColor
	{
		set
		{
		}
	}

	[Obsolete]
	public void SetColors(Color start, Color end)
	{
	}

	[SpecialName]
	private void set_startColor_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void set_endColor_Injected(ref Color value)
	{
	}
}

using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class GL
{
	[UnityEngine.Bindings.FreeFunction]
	private static void GLClear(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
	{
	}

	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor)
	{
	}

	private static void GLClear_Injected(bool clearDepth, bool clearColor, ref Color backgroundColor, float depth)
	{
	}
}

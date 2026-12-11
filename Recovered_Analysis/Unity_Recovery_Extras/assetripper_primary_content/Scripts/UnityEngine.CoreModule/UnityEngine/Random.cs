using UnityEngine.Bindings;

namespace UnityEngine;

public static class Random
{
	public static float value
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0f;
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	public static float Range(float minInclusive, float maxInclusive)
	{
		return 0f;
	}

	public static int Range(int minInclusive, int maxExclusive)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int RandomRangeInt(int minInclusive, int maxExclusive)
	{
		return 0;
	}
}

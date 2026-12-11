using UnityEngine.Bindings;

namespace UnityEngine;

public class ColorUtility
{
	[UnityEngine.Bindings.FreeFunction]
	internal static bool DoTryParseHtmlColor(string htmlString, out Color32 color)
	{
		color = default;
		return false;
	}

	public static bool TryParseHtmlString(string htmlString, out Color color)
	{
		color = default;
		return false;
	}

	public static string ToHtmlStringRGB(Color color)
	{
		return null;
	}

	public static string ToHtmlStringRGBA(Color color)
	{
		return null;
	}
}

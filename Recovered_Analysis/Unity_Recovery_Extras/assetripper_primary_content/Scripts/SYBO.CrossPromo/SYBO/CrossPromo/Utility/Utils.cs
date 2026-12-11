using System.Collections.Generic;
using SYBO.Core.Logging;
using SYBO.CrossPromo.Data;
using UnityEngine;

namespace SYBO.CrossPromo.Utility;

public static class Utils
{
	public static (string, Dictionary<string, string>) GetQueryParameters(string url)
	{
		return default;
	}

	public static string ConstructUrl(string baseUrl, Dictionary<string, string> queryParameters)
	{
		return null;
	}

	public static string EmbedDeeplinkData(string url, DeepLinkData data)
	{
		return null;
	}

	public static DeepLinkData TryGetXPDataFromDeepLinkUrl(Log logger, string url)
	{
		return null;
	}

	public static void ClearOutRenderTexture(RenderTexture renderTexture)
	{
	}
}

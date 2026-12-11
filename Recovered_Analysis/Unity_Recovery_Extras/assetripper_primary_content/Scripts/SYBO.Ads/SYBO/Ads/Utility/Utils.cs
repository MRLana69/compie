using System;
using SYBO.Core.Logging;

namespace SYBO.Ads.Utility;

public static class Utils
{
	public static T FindValidInstance<T>(Log logger, params object[] constructorArguments) where T : class, IInstanceValidator
	{
		return null;
	}

	public static Type[] Ads_GetAllClassesWithInterface(this AppDomain appDomain, string assemblyPrefixFilter = null, params Type[] interfaceTypes)
	{
		return null;
	}
}

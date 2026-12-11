using System;

namespace SYBO.Build.Utilities;

public static class ReflectionUtils
{
	public static Type[] GetAllDerivedTypes(this AppDomain appDomain, Type baseType, bool includeBaseType = true, string assemblyPrefixFilter = null)
	{
		return null;
	}

	public static Type[] GetAllInterfaceImplementations(this AppDomain appDomain, string assemblyPrefixFilter = null, params Type[] interfaceTypes)
	{
		return null;
	}
}

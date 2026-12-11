using System.Diagnostics;
using System.Dynamic;

namespace System.Runtime.CompilerServices;

[DebuggerStepThrough]
public static class RuntimeOps
{
	[Obsolete]
	public static bool ExpandoTryGetValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase, out object value)
	{
		value = null;
		return false;
	}

	[Obsolete]
	public static object ExpandoTrySetValue(ExpandoObject expando, object indexClass, int index, object value, string name, bool ignoreCase)
	{
		return null;
	}

	[Obsolete]
	public static bool ExpandoTryDeleteValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase)
	{
		return false;
	}

	[Obsolete]
	public static bool ExpandoCheckVersion(ExpandoObject expando, object version)
	{
		return false;
	}

	[Obsolete]
	public static void ExpandoPromoteClass(ExpandoObject expando, object oldClass, object newClass)
	{
	}
}

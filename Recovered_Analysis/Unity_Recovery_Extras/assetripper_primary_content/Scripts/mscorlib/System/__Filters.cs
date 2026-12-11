using System.Reflection;

namespace System;

[Serializable]
internal class __Filters
{
	internal static readonly __Filters Instance;

	internal virtual bool FilterAttribute(MemberInfo m, object filterCriteria)
	{
		return false;
	}

	internal virtual bool FilterName(MemberInfo m, object filterCriteria)
	{
		return false;
	}

	internal virtual bool FilterIgnoreCase(MemberInfo m, object filterCriteria)
	{
		return false;
	}
}

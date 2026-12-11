using System.Diagnostics;
using System.Globalization;

namespace System.Reflection;

internal abstract class RtFieldInfo : RuntimeFieldInfo
{
	internal object UnsafeGetValue(object obj)
	{
		return null;
	}

	internal void CheckConsistency(object target)
	{
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	internal void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
	{
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public override void SetValueDirect(TypedReference obj, object value)
	{
	}
}

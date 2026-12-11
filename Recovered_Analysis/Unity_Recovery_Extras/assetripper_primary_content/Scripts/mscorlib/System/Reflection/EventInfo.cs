using System.Diagnostics;
using System.Runtime.InteropServices;
using Mono;

namespace System.Reflection;

[Serializable]
[StructLayout((LayoutKind)0)]
public abstract class EventInfo : MemberInfo, _EventInfo
{
	private delegate void AddEventAdapter(object _this, Delegate dele);

	private AddEventAdapter cached_add_event;

	public virtual Type EventHandlerType => null;

	public override MemberTypes MemberType => (MemberTypes)0;

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual void AddEventHandler(object target, Delegate handler)
	{
	}

	public MethodInfo GetAddMethod()
	{
		return null;
	}

	public abstract MethodInfo GetAddMethod(bool nonPublic);

	public abstract MethodInfo GetRaiseMethod(bool nonPublic);

	public MethodInfo GetRemoveMethod()
	{
		return null;
	}

	public abstract MethodInfo GetRemoveMethod(bool nonPublic);

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual void RemoveEventHandler(object target, Delegate handler)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(EventInfo left, EventInfo right)
	{
		return false;
	}

	public static bool operator !=(EventInfo left, EventInfo right)
	{
		return false;
	}

	private static EventInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle)
	{
		return null;
	}

	internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType)
	{
		return null;
	}
}

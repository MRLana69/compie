using System.Collections;
using System.Reflection;

namespace System.ComponentModel.Design.Serialization;

public sealed class InstanceDescriptor
{
	private MemberInfo member;

	private ICollection arguments;

	private bool isComplete;

	public InstanceDescriptor(MemberInfo member, ICollection arguments)
	{
	}

	public InstanceDescriptor(MemberInfo member, ICollection arguments, bool isComplete)
	{
	}

	public object Invoke()
	{
		return null;
	}
}

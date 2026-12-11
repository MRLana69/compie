namespace System.Reflection;

[Serializable]
public struct CustomAttributeNamedArgument(MemberInfo memberInfo, object value)
{
	private CustomAttributeTypedArgument typedArgument = default;

	private MemberInfo memberInfo = null;

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

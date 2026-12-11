namespace System.Reflection;

[Serializable]
public sealed class DefaultMemberAttribute : Attribute
{
	private string m_memberName;

	public string MemberName => null;

	public DefaultMemberAttribute(string memberName)
	{
	}
}

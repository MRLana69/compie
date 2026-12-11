namespace System.Reflection;

public sealed class AssemblyDelaySignAttribute : Attribute
{
	private bool m_delaySign;

	public AssemblyDelaySignAttribute(bool delaySign)
	{
	}
}

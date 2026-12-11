namespace System.Reflection;

public sealed class AssemblyInformationalVersionAttribute : Attribute
{
	private string m_informationalVersion;

	public AssemblyInformationalVersionAttribute(string informationalVersion)
	{
	}
}

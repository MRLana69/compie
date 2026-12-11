namespace System.Reflection;

public sealed class AssemblyConfigurationAttribute : Attribute
{
	private string m_configuration;

	public AssemblyConfigurationAttribute(string configuration)
	{
	}
}

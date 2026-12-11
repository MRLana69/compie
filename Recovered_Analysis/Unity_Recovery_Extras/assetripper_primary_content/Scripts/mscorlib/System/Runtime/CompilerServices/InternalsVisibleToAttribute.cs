namespace System.Runtime.CompilerServices;

public sealed class InternalsVisibleToAttribute : Attribute
{
	private string _assemblyName;

	private bool _allInternalsVisible;

	public string AssemblyName => null;

	public bool AllInternalsVisible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public InternalsVisibleToAttribute(string assemblyName)
	{
	}
}

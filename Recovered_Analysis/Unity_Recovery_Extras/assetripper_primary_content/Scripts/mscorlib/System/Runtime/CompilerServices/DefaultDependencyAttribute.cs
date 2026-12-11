namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class DefaultDependencyAttribute : Attribute
{
	private LoadHint loadHint;

	public DefaultDependencyAttribute(LoadHint loadHintArgument)
	{
	}
}

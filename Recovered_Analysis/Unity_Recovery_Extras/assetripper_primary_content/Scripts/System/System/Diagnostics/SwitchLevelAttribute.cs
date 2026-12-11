namespace System.Diagnostics;

public sealed class SwitchLevelAttribute : Attribute
{
	private Type type;

	public Type SwitchLevelType
	{
		set
		{
		}
	}

	public SwitchLevelAttribute(Type switchLevelType)
	{
	}
}

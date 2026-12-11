namespace System.Runtime.CompilerServices;

[Serializable]
public abstract class CustomConstantAttribute : Attribute
{
	public abstract object Value { get; }
}

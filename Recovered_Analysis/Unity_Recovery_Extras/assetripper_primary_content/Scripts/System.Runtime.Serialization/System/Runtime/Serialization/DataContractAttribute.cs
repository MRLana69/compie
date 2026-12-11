namespace System.Runtime.Serialization;

public sealed class DataContractAttribute : Attribute
{
	private bool isReference;

	public bool IsReference => false;
}

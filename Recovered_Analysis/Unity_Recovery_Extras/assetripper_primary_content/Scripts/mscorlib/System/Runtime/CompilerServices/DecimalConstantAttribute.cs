namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class DecimalConstantAttribute : Attribute
{
	private decimal dec;

	public decimal Value => 0m;

	public DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low)
	{
	}
}

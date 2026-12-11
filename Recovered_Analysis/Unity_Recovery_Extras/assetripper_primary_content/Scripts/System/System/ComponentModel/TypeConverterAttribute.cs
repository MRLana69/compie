namespace System.ComponentModel;

public sealed class TypeConverterAttribute : Attribute
{
	private string typeName;

	public static readonly TypeConverterAttribute Default;

	public string ConverterTypeName => null;

	public TypeConverterAttribute()
	{
	}

	public TypeConverterAttribute(Type type)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

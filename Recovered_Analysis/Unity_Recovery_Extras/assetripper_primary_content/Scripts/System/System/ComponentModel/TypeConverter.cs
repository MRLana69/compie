using System.Globalization;

namespace System.ComponentModel;

public class TypeConverter
{
	public class StandardValuesCollection
	{
	}

	private const string s_UseCompatibleTypeConverterBehavior = "UseCompatibleTypeConverterBehavior";

	private static bool useCompatibleTypeConversion;

	public bool CanConvertFrom(Type sourceType)
	{
		return false;
	}

	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return false;
	}

	public bool CanConvertTo(Type destinationType)
	{
		return false;
	}

	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return false;
	}

	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return null;
	}

	public object ConvertFromString(string text)
	{
		return null;
	}

	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		return null;
	}

	public string ConvertToInvariantString(object value)
	{
		return null;
	}

	public string ConvertToInvariantString(ITypeDescriptorContext context, object value)
	{
		return null;
	}

	public string ConvertToString(object value)
	{
		return null;
	}

	public string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return null;
	}

	protected Exception GetConvertFromException(object value)
	{
		return null;
	}

	protected Exception GetConvertToException(object value, Type destinationType)
	{
		return null;
	}
}

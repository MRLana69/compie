using System.Globalization;

namespace System.ComponentModel;

public class BooleanConverter : TypeConverter
{
	private static StandardValuesCollection values;

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return false;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return null;
	}
}

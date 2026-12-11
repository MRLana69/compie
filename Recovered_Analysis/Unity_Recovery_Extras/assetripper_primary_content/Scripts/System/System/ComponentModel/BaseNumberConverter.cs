using System.Globalization;

namespace System.ComponentModel;

public abstract class BaseNumberConverter : TypeConverter
{
	internal virtual bool AllowHex => false;

	internal abstract Type TargetType { get; }

	internal abstract object FromString(string value, int radix);

	internal abstract object FromString(string value, NumberFormatInfo formatInfo);

	internal virtual Exception FromStringError(string failedText, Exception innerException)
	{
		return null;
	}

	internal abstract string ToString(object value, NumberFormatInfo formatInfo);

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		return false;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		return null;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		return null;
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type t)
	{
		return false;
	}
}

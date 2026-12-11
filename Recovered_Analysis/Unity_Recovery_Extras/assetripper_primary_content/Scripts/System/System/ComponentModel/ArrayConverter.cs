using System.Globalization;

namespace System.ComponentModel;

public class ArrayConverter : CollectionConverter
{
	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		return null;
	}
}

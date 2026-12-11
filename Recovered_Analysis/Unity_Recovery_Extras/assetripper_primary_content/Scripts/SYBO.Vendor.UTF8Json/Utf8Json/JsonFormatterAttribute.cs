using System;

namespace Utf8Json;

public class JsonFormatterAttribute : Attribute
{
	public Type FormatterType { get; private set; }

	public object[] Arguments { get; }

	public JsonFormatterAttribute(Type formatterType)
	{
	}
}

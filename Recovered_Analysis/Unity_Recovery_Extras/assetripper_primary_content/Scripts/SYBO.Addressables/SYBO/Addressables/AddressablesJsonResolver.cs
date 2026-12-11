using Utf8Json;

namespace SYBO.Addressables;

public class AddressablesJsonResolver : IJsonFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IJsonFormatter<T> formatter;

		static FormatterCache()
		{
		}
	}

	public static readonly IJsonFormatterResolver Instance;

	private AddressablesJsonResolver()
	{
	}

	public IJsonFormatter<T> GetFormatter<T>()
	{
		return null;
	}
}

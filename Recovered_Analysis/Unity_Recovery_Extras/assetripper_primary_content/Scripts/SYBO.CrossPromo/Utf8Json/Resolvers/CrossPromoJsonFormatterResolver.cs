namespace Utf8Json.Resolvers;

public class CrossPromoJsonFormatterResolver : IJsonFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IJsonFormatter<T> formatter;

		static FormatterCache()
		{
		}
	}

	public static readonly IJsonFormatterResolver Instance;

	private CrossPromoJsonFormatterResolver()
	{
	}

	public IJsonFormatter<T> GetFormatter<T>()
	{
		return null;
	}
}

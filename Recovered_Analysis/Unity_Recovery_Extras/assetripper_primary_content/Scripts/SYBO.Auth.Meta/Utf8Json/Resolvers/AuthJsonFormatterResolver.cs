namespace Utf8Json.Resolvers;

public class AuthJsonFormatterResolver : IJsonFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IJsonFormatter<T> formatter;

		static FormatterCache()
		{
		}
	}

	public static readonly IJsonFormatterResolver Instance;

	private AuthJsonFormatterResolver()
	{
	}

	public IJsonFormatter<T> GetFormatter<T>()
	{
		return null;
	}
}

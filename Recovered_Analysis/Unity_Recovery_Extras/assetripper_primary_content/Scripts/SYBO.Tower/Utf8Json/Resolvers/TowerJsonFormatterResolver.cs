namespace Utf8Json.Resolvers;

public class TowerJsonFormatterResolver : IJsonFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IJsonFormatter<T> formatter;

		static FormatterCache()
		{
		}
	}

	public static readonly IJsonFormatterResolver Instance;

	private TowerJsonFormatterResolver()
	{
	}

	public IJsonFormatter<T> GetFormatter<T>()
	{
		return null;
	}
}

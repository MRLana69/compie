using Utf8Json;

namespace SYBO.Vendor.UTF8Json;

public class CompositeResolver<I> : IJsonFormatterResolver
{
	private static class FormatterCache<T>
	{
		public static readonly IJsonFormatter<T> formatter;

		static FormatterCache()
		{
		}
	}

	private static IJsonFormatterResolver[] Resolvers;

	public static CompositeResolver<I> Make(params IJsonFormatterResolver[] resolvers)
	{
		return null;
	}

	IJsonFormatter<T> IJsonFormatterResolver.GetFormatter<T>()
	{
		return null;
	}
}

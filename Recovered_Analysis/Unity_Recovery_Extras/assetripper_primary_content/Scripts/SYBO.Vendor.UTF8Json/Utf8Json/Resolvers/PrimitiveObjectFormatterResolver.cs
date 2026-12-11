namespace Utf8Json.Resolvers;

public class PrimitiveObjectFormatterResolver : IJsonFormatterResolver
{
	public static readonly IJsonFormatterResolver Instance;

	public IJsonFormatter<T> GetFormatter<T>()
	{
		return null;
	}
}

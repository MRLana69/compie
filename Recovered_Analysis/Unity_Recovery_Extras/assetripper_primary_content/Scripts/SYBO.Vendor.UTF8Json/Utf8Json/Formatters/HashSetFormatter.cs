using System.Collections.Generic;

namespace Utf8Json.Formatters;

public sealed class HashSetFormatter<T> : CollectionFormatterBase<T, HashSet<T>, HashSet<T>.Enumerator, HashSet<T>>
{
}

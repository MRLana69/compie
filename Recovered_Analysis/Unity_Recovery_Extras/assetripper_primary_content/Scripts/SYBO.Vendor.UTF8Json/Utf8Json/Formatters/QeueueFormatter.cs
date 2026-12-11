using System.Collections.Generic;

namespace Utf8Json.Formatters;

public sealed class QeueueFormatter<T> : CollectionFormatterBase<T, Queue<T>, Queue<T>.Enumerator, Queue<T>>
{
}

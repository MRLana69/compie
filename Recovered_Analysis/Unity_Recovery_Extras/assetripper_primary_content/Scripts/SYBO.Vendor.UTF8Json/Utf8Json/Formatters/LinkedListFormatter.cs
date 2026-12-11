using System.Collections.Generic;

namespace Utf8Json.Formatters;

public sealed class LinkedListFormatter<T> : CollectionFormatterBase<T, LinkedList<T>, LinkedList<T>.Enumerator, LinkedList<T>>
{
}

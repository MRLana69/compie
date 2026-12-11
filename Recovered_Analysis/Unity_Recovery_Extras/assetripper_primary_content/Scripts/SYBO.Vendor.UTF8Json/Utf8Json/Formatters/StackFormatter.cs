using System.Collections.Generic;
using Utf8Json.Internal;

namespace Utf8Json.Formatters;

public sealed class StackFormatter<T> : CollectionFormatterBase<T, ArrayBuffer<T>, Stack<T>.Enumerator, Stack<T>>
{
}

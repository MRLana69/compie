using System.Collections.Generic;
using Utf8Json.Internal;

namespace Utf8Json.Formatters;

public sealed class InterfaceEnumerableFormatter<T> : CollectionFormatterBase<T, ArrayBuffer<T>, IEnumerable<T>>
{
}

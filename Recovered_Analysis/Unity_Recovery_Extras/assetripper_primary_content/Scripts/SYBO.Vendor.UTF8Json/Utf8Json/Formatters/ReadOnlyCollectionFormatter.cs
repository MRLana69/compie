using System.Collections.ObjectModel;
using Utf8Json.Internal;

namespace Utf8Json.Formatters;

public sealed class ReadOnlyCollectionFormatter<T> : CollectionFormatterBase<T, ArrayBuffer<T>, ReadOnlyCollection<T>>
{
}

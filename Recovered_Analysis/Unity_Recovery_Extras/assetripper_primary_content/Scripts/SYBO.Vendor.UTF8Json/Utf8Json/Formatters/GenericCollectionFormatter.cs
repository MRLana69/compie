using System.Collections.Generic;

namespace Utf8Json.Formatters;

public sealed class GenericCollectionFormatter<TElement, TCollection> : CollectionFormatterBase<TElement, TCollection> where TCollection : class, ICollection<TElement>, new()
{
}

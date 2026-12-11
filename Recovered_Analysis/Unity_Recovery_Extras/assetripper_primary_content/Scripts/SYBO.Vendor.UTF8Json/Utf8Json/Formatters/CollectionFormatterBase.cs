using System.Collections.Generic;

namespace Utf8Json.Formatters;

public abstract class CollectionFormatterBase<TElement, TIntermediate, TEnumerator, TCollection> where TEnumerator : IEnumerator<TElement> where TCollection : class, IEnumerable<TElement>
{
}
public abstract class CollectionFormatterBase<TElement, TIntermediate, TCollection> : CollectionFormatterBase<TElement, TIntermediate, IEnumerator<TElement>, TCollection> where TCollection : class, IEnumerable<TElement>
{
}
public abstract class CollectionFormatterBase<TElement, TCollection> : CollectionFormatterBase<TElement, TCollection, TCollection> where TCollection : class, IEnumerable<TElement>
{
}

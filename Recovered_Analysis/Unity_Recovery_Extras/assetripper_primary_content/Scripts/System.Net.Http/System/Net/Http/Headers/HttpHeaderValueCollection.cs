using System.Collections;
using System.Collections.Generic;

namespace System.Net.Http.Headers;

public sealed class HttpHeaderValueCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable where T : class
{
	private readonly List<T> list;

	private readonly HttpHeaders headers;

	private readonly HeaderInfo headerInfo;

	private List<string> invalidValues;

	public int Count => 0;

	internal List<string> InvalidValues => null;

	public bool IsReadOnly => false;

	internal HttpHeaderValueCollection(HttpHeaders headers, HeaderInfo headerInfo)
	{
	}

	public void Add(T item)
	{
	}

	internal void AddRange(List<T> values)
	{
	}

	internal void AddInvalidValue(string invalidValue)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	internal T Find(Predicate<T> predicate)
	{
		return null;
	}
}

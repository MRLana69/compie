using System.Collections;
using System.Collections.Generic;

namespace System.IO;

internal abstract class Iterator<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
{
	private int threadId;

	internal int state;

	internal TSource current;

	public TSource Current => default;

	object IEnumerator.Current => null;

	public Iterator()
	{
	}

	protected abstract Iterator<TSource> Clone();

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public IEnumerator<TSource> GetEnumerator()
	{
		return null;
	}

	public abstract bool MoveNext();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	void IEnumerator.Reset()
	{
	}
}

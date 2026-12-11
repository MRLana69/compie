using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XDeferredAxis<T> : IEnumerable<T>, IEnumerable where T : XObject
{
	private Func<XElement, XName, IEnumerable<T>> func;

	internal XElement element;

	internal XName name;

	public XDeferredAxis(Func<XElement, XName, IEnumerable<T>> func, XElement element, XName name)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}

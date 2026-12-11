using System;
using System.Xml.Linq;

namespace MS.Internal.Xml.Linq.ComponentModel;

internal class XDeferredSingleton<T> where T : XObject
{
	private Func<XElement, XName, T> func;

	internal XElement element;

	internal XName name;

	public XDeferredSingleton(Func<XElement, XName, T> func, XElement element, XName name)
	{
	}
}

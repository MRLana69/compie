using System.Collections.Generic;
using System.Text;

namespace System.Xml.Linq;

public abstract class XContainer : XNode
{
	internal object content;

	public XNode LastNode => null;

	internal XContainer()
	{
	}

	internal XContainer(XContainer other)
	{
	}

	public void Add(object content)
	{
	}

	public IEnumerable<XElement> Descendants()
	{
		return null;
	}

	public IEnumerable<XElement> Descendants(XName name)
	{
		return null;
	}

	public XElement Element(XName name)
	{
		return null;
	}

	public IEnumerable<XElement> Elements()
	{
		return null;
	}

	public IEnumerable<XElement> Elements(XName name)
	{
		return null;
	}

	public IEnumerable<XNode> Nodes()
	{
		return null;
	}

	public void RemoveNodes()
	{
	}

	internal virtual void AddAttribute(XAttribute a)
	{
	}

	internal virtual void AddAttributeSkipNotify(XAttribute a)
	{
	}

	internal void AddContentSkipNotify(object content)
	{
	}

	internal void AddNode(XNode n)
	{
	}

	internal void AddNodeSkipNotify(XNode n)
	{
	}

	internal void AddString(string s)
	{
	}

	internal void AddStringSkipNotify(string s)
	{
	}

	internal void AppendNode(XNode n)
	{
	}

	internal void AppendNodeSkipNotify(XNode n)
	{
	}

	internal override void AppendText(StringBuilder sb)
	{
	}

	internal void ConvertTextToNode()
	{
	}

	internal static string GetDateTimeString(DateTime value)
	{
		return null;
	}

	internal IEnumerable<XElement> GetDescendants(XName name, bool self)
	{
		return null;
	}

	private IEnumerable<XElement> GetElements(XName name)
	{
		return null;
	}

	internal static string GetStringValue(object value)
	{
		return null;
	}

	internal void ReadContentFrom(XmlReader r)
	{
	}

	internal void ReadContentFrom(XmlReader r, LoadOptions o)
	{
	}

	internal void RemoveNode(XNode n)
	{
	}

	private void RemoveNodesSkipNotify()
	{
	}

	internal virtual void ValidateNode(XNode node, XNode previous)
	{
	}

	internal virtual void ValidateString(string s)
	{
	}

	internal void WriteContentTo(XmlWriter writer)
	{
	}
}

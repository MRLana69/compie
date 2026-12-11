using System.Xml.XPath;

namespace MS.Internal.Xml.Cache;

internal sealed class XPathNodeInfoAtom
{
	private string localName;

	private string namespaceUri;

	private string prefix;

	private XPathNode[] pageParent;

	private XPathNode[] pageSibling;

	private XPathDocument doc;

	private int lineNumBase;

	private int linePosBase;

	private XPathNodePageInfo pageInfo;

	public XPathNodePageInfo PageInfo => null;

	public string LocalName => null;

	public string NamespaceUri => null;

	public string Prefix => null;

	public XPathNode[] SiblingPage => null;

	public XPathNode[] ParentPage => null;

	public XPathDocument Document => null;

	public int LineNumberBase => 0;

	public int LinePositionBase => 0;
}

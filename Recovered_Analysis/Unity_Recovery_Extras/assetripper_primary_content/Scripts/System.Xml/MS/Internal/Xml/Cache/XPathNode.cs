using System.Xml.XPath;

namespace MS.Internal.Xml.Cache;

internal struct XPathNode
{
	private XPathNodeInfoAtom info;

	private ushort idxSibling;

	private ushort idxParent;

	private ushort idxSimilar;

	private ushort posOffset;

	private uint props;

	private string value;

	public XPathNodeType NodeType => XPathNodeType.Root;

	public string Prefix => null;

	public string LocalName => null;

	public string NamespaceUri => null;

	public XPathDocument Document => null;

	public int LineNumber => 0;

	public int LinePosition => 0;

	public int CollapsedLinePosition => 0;

	public XPathNodePageInfo PageInfo => null;

	public bool IsXmlNamespaceNode => false;

	public bool HasSibling => false;

	public bool HasCollapsedText => false;

	public bool IsText => false;

	public bool HasNamespaceDecls => false;

	public string Value => null;

	public int GetParent(out XPathNode[] pageNode)
	{
		pageNode = null;
		return 0;
	}

	public int GetSibling(out XPathNode[] pageNode)
	{
		pageNode = null;
		return 0;
	}
}

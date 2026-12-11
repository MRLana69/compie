namespace MS.Internal.Xml.Cache;

internal sealed class XPathNodePageInfo
{
	private int pageNum;

	private int nodeCount;

	private XPathNode[] pageNext;

	public int PageNumber => 0;

	public int NodeCount => 0;

	public XPathNode[] NextPage => null;
}

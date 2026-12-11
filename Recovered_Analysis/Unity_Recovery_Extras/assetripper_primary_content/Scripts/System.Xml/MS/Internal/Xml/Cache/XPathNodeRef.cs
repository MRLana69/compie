namespace MS.Internal.Xml.Cache;

internal struct XPathNodeRef(XPathNode[] page, int idx)
{
	private XPathNode[] page = null;

	private int idx = 0;

	public XPathNode[] Page => null;

	public int Index => 0;

	public override int GetHashCode()
	{
		return 0;
	}
}

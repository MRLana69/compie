namespace System.Xml.Linq;

public class XDocumentType : XNode
{
	private string name;

	private string publicId;

	private string systemId;

	private string internalSubset;

	private System.Xml.IDtdInfo dtdInfo;

	public string InternalSubset => null;

	public string Name => null;

	public override XmlNodeType NodeType => XmlNodeType.None;

	public string PublicId => null;

	public string SystemId => null;

	public XDocumentType(string name, string publicId, string systemId, string internalSubset)
	{
	}

	public XDocumentType(XDocumentType other)
	{
	}

	internal XDocumentType(string name, string publicId, string systemId, string internalSubset, System.Xml.IDtdInfo dtdInfo)
	{
	}

	public override void WriteTo(XmlWriter writer)
	{
	}

	internal override XNode CloneNode()
	{
		return null;
	}
}

namespace System.Xml.Serialization;

internal class XmlTypeConvertorAttribute : Attribute
{
	public string Method { get; private set; }

	public XmlTypeConvertorAttribute(string method)
	{
	}
}

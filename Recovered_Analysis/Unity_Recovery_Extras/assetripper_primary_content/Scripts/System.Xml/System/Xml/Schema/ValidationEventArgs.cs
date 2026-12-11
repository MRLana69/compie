namespace System.Xml.Schema;

public class ValidationEventArgs : EventArgs
{
	private XmlSchemaException ex;

	private XmlSeverityType severity;

	public XmlSeverityType Severity => XmlSeverityType.Error;

	public XmlSchemaException Exception => null;

	internal ValidationEventArgs(XmlSchemaException ex)
	{
	}

	internal ValidationEventArgs(XmlSchemaException ex, XmlSeverityType severity)
	{
	}
}

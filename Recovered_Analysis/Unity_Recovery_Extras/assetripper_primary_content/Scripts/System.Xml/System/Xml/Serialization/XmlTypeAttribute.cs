using System.Text;

namespace System.Xml.Serialization;

public class XmlTypeAttribute : Attribute
{
	private bool includeInSchema;

	private string ns;

	private string typeName;

	public bool IncludeInSchema => false;

	public string Namespace => null;

	public string TypeName => null;

	internal void AddKeyHash(StringBuilder sb)
	{
	}
}

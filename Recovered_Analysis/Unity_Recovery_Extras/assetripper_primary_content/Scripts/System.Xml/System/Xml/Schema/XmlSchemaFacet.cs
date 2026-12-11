namespace System.Xml.Schema;

public abstract class XmlSchemaFacet : XmlSchemaAnnotated
{
	private string value;

	private bool isFixed;

	private FacetType facetType;

	public string Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual bool IsFixed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal FacetType FacetType
	{
		get
		{
			return FacetType.None;
		}
		set
		{
		}
	}
}

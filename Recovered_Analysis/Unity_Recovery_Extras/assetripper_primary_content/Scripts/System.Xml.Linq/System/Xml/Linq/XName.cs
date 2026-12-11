using System.Runtime.Serialization;

namespace System.Xml.Linq;

[Serializable]
public sealed class XName : IEquatable<XName>, ISerializable
{
	private XNamespace ns;

	private string localName;

	private int hashCode;

	public string LocalName => null;

	public XNamespace Namespace => null;

	public string NamespaceName => null;

	internal XName(XNamespace ns, string localName)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public static XName Get(string expandedName)
	{
		return null;
	}

	public static XName Get(string localName, string namespaceName)
	{
		return null;
	}

	public static implicit operator XName(string expandedName)
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(XName left, XName right)
	{
		return false;
	}

	public static bool operator !=(XName left, XName right)
	{
		return false;
	}

	bool IEquatable<XName>.Equals(XName other)
	{
		return false;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal XName()
	{
	}
}

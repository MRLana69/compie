namespace System.Runtime.Serialization;

public struct SerializationEntry
{
	private Type m_type = null;

	private object m_value = null;

	private string m_name = null;

	public object Value => null;

	public string Name => null;

	internal SerializationEntry(string entryName, object entryValue, Type entryType)
	{
	}
}

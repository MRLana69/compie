using System.Collections;

namespace System.Runtime.Serialization;

public sealed class SerializationInfoEnumerator : IEnumerator
{
	private string[] m_members;

	private object[] m_data;

	private Type[] m_types;

	private int m_numItems;

	private int m_currItem;

	private bool m_current;

	object IEnumerator.Current => null;

	public SerializationEntry Current => default;

	public string Name => null;

	public object Value => null;

	public Type ObjectType => null;

	internal SerializationInfoEnumerator(string[] members, object[] info, Type[] types, int numItems)
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}

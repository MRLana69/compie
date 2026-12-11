using System.Reflection;

namespace System.Runtime.Serialization;

internal class ValueTypeFixupInfo
{
	private long m_containerID;

	private FieldInfo m_parentField;

	private int[] m_parentIndex;

	public long ContainerID => 0L;

	public FieldInfo ParentField => null;

	public int[] ParentIndex => null;

	public ValueTypeFixupInfo(long containerID, FieldInfo member, int[] parentIndex)
	{
	}
}

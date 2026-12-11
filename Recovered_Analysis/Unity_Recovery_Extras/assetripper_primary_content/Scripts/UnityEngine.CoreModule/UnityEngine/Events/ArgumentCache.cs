using System;

namespace UnityEngine.Events;

[Serializable]
internal class ArgumentCache : ISerializationCallbackReceiver
{
	[SerializeField]
	private Object m_ObjectArgument;

	[SerializeField]
	private string m_ObjectArgumentAssemblyTypeName;

	[SerializeField]
	private int m_IntArgument;

	[SerializeField]
	private float m_FloatArgument;

	[SerializeField]
	private string m_StringArgument;

	[SerializeField]
	private bool m_BoolArgument;

	public Object unityObjectArgument => null;

	public string unityObjectArgumentAssemblyTypeName => null;

	public int intArgument => 0;

	public float floatArgument => 0f;

	public string stringArgument => null;

	public bool boolArgument => false;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}

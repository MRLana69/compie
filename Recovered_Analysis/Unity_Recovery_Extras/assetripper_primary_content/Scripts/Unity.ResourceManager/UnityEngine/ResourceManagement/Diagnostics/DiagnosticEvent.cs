using System;

namespace UnityEngine.ResourceManagement.Diagnostics;

[Serializable]
public struct DiagnosticEvent
{
	[SerializeField]
	private string m_Graph = null;

	[SerializeField]
	private int[] m_Dependencies = null;

	[SerializeField]
	private int m_ObjectId = 0;

	[SerializeField]
	private string m_DisplayName = null;

	[SerializeField]
	private int m_Stream = 0;

	[SerializeField]
	private int m_Frame = 0;

	[SerializeField]
	private int m_Value = 0;

	public string Graph => null;

	public int ObjectId => 0;

	public string DisplayName => null;

	public int[] Dependencies => null;

	public int Stream => 0;

	public int Frame => 0;

	public int Value => 0;

	public DiagnosticEvent(string graph, string name, int id, int stream, int frame, int value, int[] deps)
	{
	}

	internal byte[] Serialize()
	{
		return null;
	}

	public static DiagnosticEvent Deserialize(byte[] data)
	{
		return default;
	}
}

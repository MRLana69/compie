namespace UnityEngine.ResourceManagement.ResourceProviders;

public struct InstantiationParameters
{
	private Vector3 m_Position = default;

	private Quaternion m_Rotation = default;

	private Transform m_Parent = null;

	private bool m_InstantiateInWorldPosition = false;

	private bool m_SetPositionRotation = false;

	public Vector3 Position => default;

	public Quaternion Rotation => default;

	public Transform Parent => null;

	public bool InstantiateInWorldPosition => false;

	public bool SetPositionRotation => false;

	public InstantiationParameters(Transform parent, bool instantiateInWorldSpace)
	{
	}

	public InstantiationParameters(Vector3 position, Quaternion rotation, Transform parent)
	{
	}

	public TObject Instantiate<TObject>(TObject source) where TObject : Object
	{
		return null;
	}
}

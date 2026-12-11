using UnityEngine;

public class RenderQueueModifier : MonoBehaviour
{
	public enum RenderType
	{
		FRONT = 0,
		BACK = 1
	}

	public UIWidget m_target;

	public RenderType m_type;

	private Renderer[] _renderers;

	private int _lastQueue;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}
}

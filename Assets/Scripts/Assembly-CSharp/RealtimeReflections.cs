using UnityEngine;

public class RealtimeReflections : MonoBehaviour
{
	public int cubemapSize;

	public float nearClip;

	public float farClip;

	public bool oneFacePerFrame;

	public Material[] materials;

	public ReflectionProbe[] reflectionProbes;

	public LayerMask layerMask;

	private Camera cam;

	private RenderTexture renderTexture;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private void UpdateCubemap(int faceMask)
	{
	}

	private void OnDisable()
	{
	}
}

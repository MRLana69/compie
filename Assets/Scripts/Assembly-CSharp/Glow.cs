using UnityEngine;

public class Glow : MonoBehaviour
{
	private MeshRenderer meshRenderer;

	private bool _isDebugGlowEnabled;

	public bool IsDebugGlowEnabled
	{
		get
		{
			return false;
		}
		internal set
		{
		}
	}

	public void Awake()
	{
	}

	public void SetVisible(bool visible)
	{
	}
}

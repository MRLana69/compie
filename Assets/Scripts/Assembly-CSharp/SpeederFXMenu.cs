using UnityEngine;

public class SpeederFXMenu : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem[] _particleSystems;

	[SerializeField]
	private Renderer[] _renderes;

	[SerializeField]
	private TrailRenderer[] _trailRenderes;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void HandleOnSpeederStart()
	{
	}

	private void HandleOnSpeederEnd()
	{
	}
}

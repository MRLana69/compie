using UnityEngine;

public class SuperMysteryBoxEffect : MonoBehaviour
{
	private const string GLOW_MATERIAL_COLOR_NAME = "_TintColor";

	private const float GLOW_ANI_SPEED = 0.5f;

	public ParticleSystem[] particleSystems;

	public Renderer[] glowRenderers;

	private float _glowAniFactor;

	private bool _glowShouldBeOn;

	private Color[] _glowBaseColors;

	private Material[] _glowMaterials;

	public bool isRendering { get; set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void StartEffect()
	{
	}

	public void StopEffect()
	{
	}

	public void SetVisible(bool visible)
	{
	}

	public void FastForwardEffect(int time)
	{
	}

	private void ApplyGlowAniFactor()
	{
	}
}

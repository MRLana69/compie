using System.Runtime.CompilerServices;
using SYBO.Subway.Cameras;
using SYBO.Subway.Characters;
using SYBO.Subway.Visuals;
using UnityEngine;

internal class CharacterRenderingEffects : MonoBehaviour
{
	public delegate void OnDoubleJumpDelegate();

	[SerializeField]
	private Renderer leftJumpThruster;

	[SerializeField]
	private Renderer rightJumpThruster;

	[SerializeField]
	private float thrusterPlayTime;

	[SerializeField]
	private Transform _scoreBoosterRoot;

	[SerializeField]
	private Animation _scoreBoostAnimation;

	[SerializeField]
	private ParticleSystem _scoreBoostParticle;

	[SerializeField]
	private GameObject jetpackParticles;

	[SerializeField]
	private GameObject pogostickParticles;

	public ParticleFollow pogostickParticleCloud;

	public ParticleFollow jetpackParticleCloudL;

	public ParticleFollow jetpackParticleCloudR;

	[SerializeField]
	private GameObject dustPrefab;

	private ParticleSystem dustParticles;

	private AnimationState leftJumpThrusterState;

	private AnimationState rightJumpThrusterState;

	private Vector3 _starsOriginalPosition;

	private Character _character;

	private CharacterModel _characterModel;

	private CharacterCamera characterCamera;

	private Hoverboard _hoverboard;

	private RoofedCulling _environmentCulling;

	[CompilerGenerated]
	private OnDoubleJumpDelegate m_OnDoubleJump;

	public GameObject JetpackParticles => null;

	public GameObject PogostickParticles => null;

	public event OnDoubleJumpDelegate OnDoubleJump
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void Initialize(CharacterModel characterModel)
	{
	}

	public void InitializeModel(CharacterModel characterModel)
	{
	}

	public void RecreateModel(CharacterModel characterModel)
	{
	}

	private void SetupScoorboosterFX()
	{
	}

	private void SetupDoubleJumpThrusters(Transform leftFoot, Transform rightFoot)
	{
	}

	public void PlayScoreboostFX(int version)
	{
	}

	public void PlayDoubleJumpThruster()
	{
	}

	public void SetRightAndLeftParticlesActive(bool active)
	{
	}

	public void SetPogostickParticlesActive(bool active)
	{
	}

	public void ToggleDust(bool active)
	{
	}

	private void Update()
	{
	}
}

using SYBO.Subway.Routes.Prototypes;
using UnityEngine;

public class SpeedStripes : MonoBehaviour, IRouteEffectGUIListener
{
	[SerializeField]
	private float _fadeInTime;

	private Color _originalColor;

	[SerializeField]
	private Renderer[] _renderers;

	[SerializeField]
	private Material _OriginalMaterial;

	private Material _material;

	private IRouteEffectGUISubject _subject;

	[SerializeField]
	private Color[] _colorSteps;

	[SerializeField]
	private int _gearActivationThreshold;

	[SerializeField]
	private int _gearSteps;

	private Animator _animator;

	private readonly int id_Active;

	private bool _isActive;

	private Vector3 _originalScale;

	private GameObject _scalingParent;

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}

	public virtual void Initialize(IRouteEffectGUISubject subject)
	{
	}

	public virtual void DeInitialize()
	{
	}

	private void HandleOnEnteredSkatePark()
	{
	}

	private void HandleOnEnteredTallyScreen()
	{
	}

	private void HandleOnGearChanged(int gear)
	{
	}

	private void OnSpeederBoardStart()
	{
	}

	private void OnSpeederBoardStop()
	{
	}

	private void OnPogoStart()
	{
	}

	private void OnPogoStop()
	{
	}

	private void OnStartJetpack()
	{
	}

	private void OnStartHeadstart()
	{
	}

	private void OnStopHeadstart()
	{
	}

	private void Activate(float time, Color currentColor, Color colorTargetColor)
	{
	}

	private void Deactivate(float time, Color colorTarget)
	{
	}

	private void Reset()
	{
	}
}

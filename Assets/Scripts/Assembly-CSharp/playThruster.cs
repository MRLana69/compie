using SYBO.Subway.Characters;
using UnityEngine;

public class playThruster : MonoBehaviour
{
	public enum JumpStyle
	{
		Super = 0,
		Double = 1
	}

	private Hoverboard _hoverboard;

	[SerializeField]
	private Renderer[] _renderes;

	[SerializeField]
	private AnimationClip _clip;

	[SerializeField]
	private ParticleSystem _particles;

	[SerializeField]
	private float thrusterPlayTime;

	[SerializeField]
	private JumpStyle _jumpStyle;

	private AnimationState[] _states;

	private Character _character;

	private HoverboardModelPreviewFactory _factory;

	private bool addedEvent;

	private bool addedMenuEvent;

	public JumpStyle jumpStyle => JumpStyle.Super;

	public void Initialize()
	{
	}

	public void InitializeMenu(HoverboardModelPreviewFactory factory)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Factory_OnJump()
	{
	}

	private void Character_OnDoubleJump()
	{
	}

	private void Character_OnJump(float jumpHeight, bool willPlaySound)
	{
	}

	private void PlayEffects(bool playParticleEffect = true)
	{
	}
}

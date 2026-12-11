using SYBO.Subway.Characters;
using UnityEngine;

public class GliderAnimation : MonoBehaviour
{
	private Animation _animation;

	[SerializeField]
	private AnimationClip _clipClose;

	[SerializeField]
	private AnimationClip _clipOpen;

	private AnimationState _stateClose;

	private AnimationState _stateOpen;

	private Character _character;

	private HoverboardModelPreviewFactory _factory;

	private bool _open;

	private void Awake()
	{
	}

	private void HandleOnSwitchToHoverboard(HoverboardBundle hoverbooardBundle, Hoverboard.BoardAbility[] abilities)
	{
	}

	public void AddEvents()
	{
	}

	public void AddEvents(HoverboardModelPreviewFactory factory)
	{
	}

	private void OnDestroy()
	{
	}

	private void HandleOnLanding(Character character)
	{
	}

	private void HandleOnClose()
	{
	}

	private void HandleOnHangtime()
	{
	}

	private void HandleOnCloseMenu()
	{
	}

	private void HandleOnOpenMenu()
	{
	}

	public void RemoveEventHandling()
	{
	}
}

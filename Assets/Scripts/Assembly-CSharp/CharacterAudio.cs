using System.Collections.Generic;
using SYBO.Subway;
using SYBO.Subway.Characters;
using UnityEngine;

public class CharacterAudio : MonoBehaviour
{
	[SerializeField]
	private AudioClipInfo DodgeLeft;

	[SerializeField]
	private AudioClipInfo TeleboardDodgeLeft;

	[SerializeField]
	private AudioClipInfo H_Left;

	[SerializeField]
	private AudioClipInfo H_Right;

	[SerializeField]
	private AudioClipInfo StumbleSound;

	[SerializeField]
	private AudioClipInfo StumbleBushSound;

	[SerializeField]
	private AudioClipInfo StumbleSideSound;

	[SerializeField]
	private AudioClipInfo PowerupSound;

	[SerializeField]
	private AudioClipInfo PowerdownSound;

	[SerializeField]
	private AudioClipInfo[] TurboHeadstartSound;

	[SerializeField]
	private AudioClipInfo[] ScooreBoosterSound;

	[SerializeField]
	public AudioClipInfo DodgeRight;

	[SerializeField]
	public AudioClipInfo TeleboardDodgeRight;

	private Hoverboard hoverboard;

	private Character character;

	private AudioStateLoop audioStateLoop;

	private Game game;

	private Dictionary<Character.StumbleType, AudioClipInfo> stumbleClips;

	public void Awake()
	{
	}

	private void HandleOnScoreBoostActivated(int scoreboosterTier)
	{
	}

	private void HandleOnTurboHeadstartInput(int version)
	{
	}

	private void HandleOnChangeTrack(Character.OnChangeTrackDirection direction)
	{
	}

	private void HandleOnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
	{
	}

	private void JetpackOnStart()
	{
	}

	private void JetpackOnStop()
	{
	}

	private void PogostickStop()
	{
	}
}

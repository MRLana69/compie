using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Subway.Characters;
using UnityEngine;

public class SuperSneakers : CharacterModifier
{
	public delegate void OnSwitchToSuperSneakersDelegate();

	public delegate void SuperSneakerOnStopDelegate();

	[HideInInspector]
	public bool isActive;

	private Character character;

	private CharacterRendering characterRendering;

	public AudioClipInfo powerDownSound;

	private LongMagnet longMagnet;

	public float timeActiveInARow;

	public static Action OnSupersneakersTimeActiveChange;

	private static SuperSneakers instance;

	[CompilerGenerated]
	private OnSwitchToSuperSneakersDelegate m_OnSwitchToSuperSneakers;

	[CompilerGenerated]
	private SuperSneakerOnStopDelegate m_SuperSneakerOnStop;

	public override bool ShouldPauseInAlternateRoutes => false;

	public override bool ShouldPauseInJetpack => false;

	public static SuperSneakers Instance => null;

	public event OnSwitchToSuperSneakersDelegate OnSwitchToSuperSneakers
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

	public event SuperSneakerOnStopDelegate SuperSneakerOnStop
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

	public void Awake()
	{
	}

	public override void Pause()
	{
	}

	public override void Resume()
	{
	}

	public override void ExpireSoon()
	{
	}

	public void StopHack()
	{
	}

	public override void Prepare()
	{
	}

	public override IEnumerator Begin()
	{
		return null;
	}
}

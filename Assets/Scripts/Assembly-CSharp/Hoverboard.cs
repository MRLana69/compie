using System.Collections;
using System.Runtime.CompilerServices;
using Info;
using SYBO.Subway.Characters;
using UnityEngine;

public class Hoverboard : CharacterModifier
{
	public enum BoardAbility
	{
		None = 0,
		Jumper = 1,
		Lowrider = 2,
		HighSpeed = 3,
		Speed = 4,
		DoubleJump = 5,
		Glider = 6,
		Teleport = 7,
		Vanity = 8
	}

	public delegate void OnSwitchToHoverboardDelegate(HoverboardBundle hoverbooardBundle, BoardAbility[] abilities);

	public delegate void OnEndHoverboardDelegate();

	public delegate void OnHoverboardJumpDelegate();

	public delegate void OnRunDelegate();

	public delegate void OnSpeedStartDelegate();

	public delegate void OnSpeedEndDelegate();

	private bool isJumper;

	private bool isLowrider;

	private bool isHighSpeedBoard;

	private bool isSpeedBoard;

	private bool isGlider;

	private bool isVTol;

	private bool isTeleporter;

	private bool isDoubleJump;

	private bool isVanity;

	[OptionalField]
	public GameObject currentHoverboard;

	public AudioClipInfo powerDownSound;

	public float cooldownDstance;

	public float slowMotionDistance;

	public float slowDownToScale;

	private GameObject hoverboardRoot;

	public float WaitForParticlesDelay;

	public float RemoveObstaclesDistance;

	private LongMagnet longMagnet;

	private Character character;

	[HideInInspector]
	public bool isActive;

	public bool _isInCooldown;

	private bool __isAllowed;

	[HideInInspector]
	private bool _isARewardFromMysteryPowerup;

	public AudioClipInfo CrashSound;

	public AudioClipInfo StartSound;

	private static Hoverboard instance;

	private Boards.BoardId _currentRandomBoard;

	[CompilerGenerated]
	private OnSwitchToHoverboardDelegate m_OnSwitchToHoverboard;

	[CompilerGenerated]
	private OnEndHoverboardDelegate m_OnEndHoverboard;

	[CompilerGenerated]
	private OnHoverboardJumpDelegate m_OnJump;

	[CompilerGenerated]
	private OnRunDelegate m_OnRun;

	[CompilerGenerated]
	private OnSpeedStartDelegate m_OnSpeedStart;

	[CompilerGenerated]
	private OnSpeedEndDelegate m_OnSpeedEnd;

	public bool IsJumper => false;

	public bool IsLowrider => false;

	public bool IsHighSpeedBoard => false;

	public bool IsSpeedBoard => false;

	public bool IsGlider => false;

	public bool IsVTol => false;

	public bool IsTeleporter => false;

	public bool IsDoubleJump => false;

	public bool IsVanity => false;

	public bool IsInCooldown => false;

	public bool IsAllowed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsARewardFromMysteryPowerup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool ShouldPauseInJetpack => false;

	public override bool ShouldPauseInAlternateRoutes => false;

	public static Hoverboard Instance => null;

	public event OnSwitchToHoverboardDelegate OnSwitchToHoverboard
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

	public event OnEndHoverboardDelegate OnEndHoverboard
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

	public event OnHoverboardJumpDelegate OnJump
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

	public event OnRunDelegate OnRun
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

	public event OnSpeedStartDelegate OnSpeedStart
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

	public event OnSpeedEndDelegate OnSpeedEnd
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

	public void intialize()
	{
	}

	private void Game_OnCharacterModelRecreated()
	{
	}

	public override void Reset()
	{
	}

	public void SetupAbilitiesAndVisuals(HoverboardBundle hoverboardBundle)
	{
	}

	public void ResetBoardAndAbilitys()
	{
	}

	public override IEnumerator Begin()
	{
		return null;
	}

	public void PlayCrashSound()
	{
	}

	public override void Pause()
	{
	}

	public override void Resume()
	{
	}

	private void FinishRandomBoard()
	{
	}

	public override void ExpireSoon()
	{
	}

	public void HardReset()
	{
	}

	private void RaiseOnEndHoverboard()
	{
	}
}

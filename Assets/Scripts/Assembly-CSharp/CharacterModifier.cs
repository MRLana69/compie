using System.Collections;
using Info;
using UnityEngine;

public abstract class CharacterModifier : MonoBehaviour
{
	public enum StopSignal
	{
		DONT_STOP = 0,
		STOP = 1,
		STOP_NO_ENDING = 2
	}

	protected StopSignal stop;

	private bool _paused;

	public ActivePowerup _powerup;

	private IEnumerator current;

	public bool Paused
	{
		get
		{
			return false;
		}
		protected set
		{
		}
	}

	public ActivePowerup Powerup
	{
		get
		{
			return null;
		}
		protected set
		{
		}
	}

	public bool TriggeredByMysteryPowerup { get; set; }

	public StopSignal Stop
	{
		get
		{
			return StopSignal.DONT_STOP;
		}
		set
		{
		}
	}

	public virtual bool ShouldPauseInJetpack => false;

	public virtual bool ShouldPauseInAlternateRoutes => false;

	public bool IsAllowedInAlternateRoutes => false;

	public IEnumerator Current
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual void Prepare()
	{
	}

	public virtual IEnumerator Begin()
	{
		return null;
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	public virtual void Reset()
	{
	}

	public virtual void ExpireSoon()
	{
	}
}

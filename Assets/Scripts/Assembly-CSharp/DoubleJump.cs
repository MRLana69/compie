using System.Collections;
using SYBO.Subway.Characters;

public class DoubleJump : CharacterModifier
{
	public float ratio;

	public AudioClipInfo powerDownSound;

	public static bool doubleJumpEnabled;

	private static DoubleJump instance;

	private Character character;

	public override bool ShouldPauseInAlternateRoutes => false;

	public override bool ShouldPauseInJetpack => false;

	public static DoubleJump Instance => null;

	private void Awake()
	{
	}

	public override IEnumerator Begin()
	{
		return null;
	}

	public override void ExpireSoon()
	{
	}

	public override void Reset()
	{
	}

	public override void Pause()
	{
	}

	public override void Resume()
	{
	}

	public void StartDoubleJump()
	{
	}

	public void StopDoubleJump()
	{
	}
}

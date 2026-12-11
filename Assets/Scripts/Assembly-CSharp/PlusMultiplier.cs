using System.Collections;

public class PlusMultiplier : CharacterModifier
{
	public float ratio;

	public AudioClipInfo powerDownSound;

	public static bool plusMultiplierEnabled;

	private static PlusMultiplier instance;

	public static PlusMultiplier Instance => null;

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

	public void StartPlusMultiplier()
	{
	}

	public void StopPlusMultiplier()
	{
	}

	private void ResetLabelColour()
	{
	}

	private void ChangeTheMultiplier()
	{
	}
}

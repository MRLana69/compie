using System.Collections;

public class DoubleCoins : CharacterModifier
{
	public float ratio;

	public AudioClipInfo powerDownSound;

	public static bool HasDoubleCoinsModifier;

	public static int numberOfAnimationBlinks;

	private static DoubleCoins instance;

	public static DoubleCoins Instance => null;

	public void Awake()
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

	public void StartDoubleCoins()
	{
	}

	public void StopDoubleCoins()
	{
	}
}

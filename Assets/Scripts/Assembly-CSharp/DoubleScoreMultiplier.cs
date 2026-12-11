using System.Collections;

public class DoubleScoreMultiplier : CharacterModifier
{
	public float ratio;

	public AudioClipInfo powerDownSound;

	private static bool _doubleScoreActive;

	public static bool doubleScoreActive
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public override IEnumerator Begin()
	{
		return null;
	}

	public override void Reset()
	{
	}
}

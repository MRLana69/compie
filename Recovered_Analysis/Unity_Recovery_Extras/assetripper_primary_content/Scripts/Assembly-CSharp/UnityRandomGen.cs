public class UnityRandomGen : IRandomGen
{
	private static SyboRandom _random;

	public static SyboRandom DefaultRandom => null;

	public uint NextUint()
	{
		return 0u;
	}

	public float NextFloat()
	{
		return 0f;
	}
}

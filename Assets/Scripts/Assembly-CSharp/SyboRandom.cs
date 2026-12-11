using System.Collections.Generic;

public class SyboRandom
{
	private IRandomGen _randomGen;

	private static IRandomGen MakeRandomGen(uint seed)
	{
		return null;
	}

	public SyboRandom()
	{
	}

	public SyboRandom(uint seed)
	{
	}

	public SyboRandom(long seed)
	{
	}

	public SyboRandom(IRandomGen randomGen)
	{
	}

	public void SetGenerator(IRandomGen randomGen)
	{
	}

	public uint NextUint()
	{
		return 0u;
	}

	public float NextFloat()
	{
		return 0f;
	}

	public float Value()
	{
		return 0f;
	}

	public bool Bool()
	{
		return false;
	}

	public int Range(int min, int max)
	{
		return 0;
	}

	public float Range(float min, float max)
	{
		return 0f;
	}

	public T RandomElement<T>(T[] array)
	{
		return default;
	}

	public T RandomElementNoRepeats<T>(T[] array, T lastPickedElement) where T : class
	{
		return null;
	}

	public T RandomElementNoRepeats<T>(IList<T> array, T lastPickedElement) where T : class
	{
		return null;
	}

	public T RandomElement<T>(IList<T> array)
	{
		return default;
	}

	public int RandomElementIndex<T>(ICollection<T> array)
	{
		return 0;
	}

	public void Shuffle<T>(IList<T> list)
	{
	}

	public T WeightedElement<T>(IList<T> array) where T : IWeightedElement
	{
		return default;
	}
}

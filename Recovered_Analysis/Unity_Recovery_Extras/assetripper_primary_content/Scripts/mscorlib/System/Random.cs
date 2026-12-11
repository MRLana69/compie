namespace System;

[Serializable]
public class Random
{
	private int inext;

	private int inextp;

	private int[] SeedArray;

	public Random()
	{
	}

	public Random(int Seed)
	{
	}

	protected virtual double Sample()
	{
		return 0.0;
	}

	private int InternalSample()
	{
		return 0;
	}

	private double GetSampleForLargeRange()
	{
		return 0.0;
	}

	public virtual int Next(int minValue, int maxValue)
	{
		return 0;
	}

	public virtual int Next(int maxValue)
	{
		return 0;
	}
}

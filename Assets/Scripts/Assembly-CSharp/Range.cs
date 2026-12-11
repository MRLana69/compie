public abstract class Range<T>
{
	public T max { get; set; }

	public T min { get; set; }

	protected Range(T min, T max)
	{
	}

	public abstract bool IsValueWithinRange(T value);

	public override string ToString()
	{
		return null;
	}
}

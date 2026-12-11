namespace System.Runtime.Serialization.Formatters.Binary;

[Serializable]
internal sealed class IntSizedArray : ICloneable
{
	internal int[] objects;

	internal int[] negObjects;

	// C# has no syntax for parameterized property 'Item'.
	internal int get_Item(int index)
	{
		return 0;
	}

	internal void set_Item(int index, int value)
	{
	}

	public IntSizedArray()
	{
	}

	private IntSizedArray(IntSizedArray sizedArray)
	{
	}

	public object Clone()
	{
		return null;
	}

	internal void IncreaseCapacity(int index)
	{
	}
}

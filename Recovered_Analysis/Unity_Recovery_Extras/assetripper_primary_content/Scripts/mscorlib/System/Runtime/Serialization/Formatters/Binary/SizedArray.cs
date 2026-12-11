namespace System.Runtime.Serialization.Formatters.Binary;

[Serializable]
internal sealed class SizedArray : ICloneable
{
	internal object[] objects;

	internal object[] negObjects;

	// C# has no syntax for parameterized property 'Item'.
	internal object get_Item(int index)
	{
		return null;
	}

	internal void set_Item(int index, object value)
	{
	}

	internal SizedArray()
	{
	}

	internal SizedArray(int length)
	{
	}

	private SizedArray(SizedArray sizedArray)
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

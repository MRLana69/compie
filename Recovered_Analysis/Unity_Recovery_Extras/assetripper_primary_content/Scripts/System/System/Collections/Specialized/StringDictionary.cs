namespace System.Collections.Specialized;

[Serializable]
public class StringDictionary : IEnumerable
{
	internal Hashtable contents;

	// C# has no syntax for parameterized property 'Item'.
	public virtual string get_Item(string key)
	{
		return null;
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}
}

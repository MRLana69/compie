namespace System.Xml.Schema;

internal class KeySequence
{
	private TypedObject[] ks;

	private int dim;

	private int hashcode;

	private int posline;

	private int poscol;

	public int PosLine => 0;

	public int PosCol => 0;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(int index)
	{
		return null;
	}

	public void set_Item(int index, object value)
	{
	}

	internal KeySequence(int dim, int line, int col)
	{
	}

	internal bool IsQualified()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

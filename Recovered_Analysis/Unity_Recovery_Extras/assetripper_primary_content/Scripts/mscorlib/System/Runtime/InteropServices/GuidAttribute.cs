namespace System.Runtime.InteropServices;

public sealed class GuidAttribute : Attribute
{
	internal string _val;

	public string Value => null;

	public GuidAttribute(string guid)
	{
	}
}

namespace System.Runtime.Remoting.Messaging;

[Serializable]
public class Header
{
	public string HeaderNamespace;

	public bool MustUnderstand;

	public string Name;

	public object Value;
}

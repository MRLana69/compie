namespace System.Security.Cryptography;

public sealed class Oid
{
	private string m_value;

	private string m_friendlyName;

	private OidGroup m_group;

	public string Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string FriendlyName => null;

	public Oid(string oid)
	{
	}

	internal Oid(string oid, OidGroup group, bool lookupFriendlyName)
	{
	}

	public Oid(string value, string friendlyName)
	{
	}

	public Oid(Oid oid)
	{
	}
}

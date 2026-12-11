using System.Security.Permissions;

namespace System.Security;

[Serializable]
public sealed class NamedPermissionSet : PermissionSet
{
	private string name;

	private string description;

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal NamedPermissionSet()
	{
	}

	public NamedPermissionSet(string name, PermissionState state)
	{
	}

	public NamedPermissionSet(string name)
	{
	}

	public override SecurityElement ToXml()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

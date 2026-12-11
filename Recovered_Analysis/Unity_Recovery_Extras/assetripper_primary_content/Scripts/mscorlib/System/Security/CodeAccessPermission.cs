using System.Security.Permissions;

namespace System.Security;

[Serializable]
[MonoTODO]
public abstract class CodeAccessPermission : IPermission, ISecurityEncodable
{
	public void Demand()
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public abstract bool IsSubsetOf(IPermission target);

	public override string ToString()
	{
		return null;
	}

	public abstract SecurityElement ToXml();

	internal static PermissionState CheckPermissionState(PermissionState state, bool allowUnrestricted)
	{
		return PermissionState.None;
	}

	void IPermission.Demand()
	{
	}
}

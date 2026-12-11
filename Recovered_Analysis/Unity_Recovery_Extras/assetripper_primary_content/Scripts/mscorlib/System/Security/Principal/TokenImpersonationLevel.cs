namespace System.Security.Principal;

[Serializable]
public enum TokenImpersonationLevel
{
	Anonymous = 1,
	Delegation = 4,
	Identification = 2,
	Impersonation = 3,
	None = 0
}

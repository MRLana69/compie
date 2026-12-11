namespace System.Runtime.Remoting.Lifetime;

[Serializable]
public enum LeaseState
{
	Null = 0,
	Initial = 1,
	Active = 2,
	Renewing = 3,
	Expired = 4
}

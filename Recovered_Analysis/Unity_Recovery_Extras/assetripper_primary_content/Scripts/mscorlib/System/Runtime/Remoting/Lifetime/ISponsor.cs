namespace System.Runtime.Remoting.Lifetime;

public interface ISponsor
{
	TimeSpan Renewal(ILease lease);
}

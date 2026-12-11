namespace System.Runtime.Remoting.Lifetime;

public interface ILease
{
	TimeSpan CurrentLeaseTime { get; }

	LeaseState CurrentState { get; }

	TimeSpan RenewOnCallTime { get; }

	TimeSpan Renew(TimeSpan renewalTime);
}

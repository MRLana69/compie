namespace System.Security.Principal;

public interface IIdentity
{
	string AuthenticationType { get; }

	string Name { get; }
}

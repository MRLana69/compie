using System;
using System.Runtime.Serialization;

namespace SYBO.Auth.Meta;

[Serializable]
[DataContract]
public struct AuthUserLink : IEquatable<AuthUserLink>
{
	[DataMember]
	public AuthProvider Provider;

	[DataMember]
	public string ID;

	public bool Equals(AuthUserLink other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

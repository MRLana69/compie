using System;
using System.Runtime.Serialization;

namespace SYBO.Auth.Meta;

[Serializable]
[DataContract]
public struct AuthStoredIdentity : IEquatable<AuthStoredIdentity>
{
	public static readonly AuthStoredIdentity Invalid;

	[DataMember]
	public AuthUser User;

	[DataMember]
	public AuthRefreshToken RefreshToken;

	[DataMember]
	public AuthIdentityToken IdentityToken;

	[IgnoreDataMember]
	public bool IsValid => false;

	public bool Equals(AuthStoredIdentity other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

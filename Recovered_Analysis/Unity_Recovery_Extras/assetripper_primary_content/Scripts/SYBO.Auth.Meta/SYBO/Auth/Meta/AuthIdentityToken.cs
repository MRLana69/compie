using System;
using System.Runtime.Serialization;

namespace SYBO.Auth.Meta;

[Serializable]
[DataContract]
public struct AuthIdentityToken : IEquatable<AuthIdentityToken>
{
	public static readonly AuthIdentityToken Invalid;

	[DataMember]
	public string Token;

	[DataMember]
	public DateTime ExpiresAt;

	[IgnoreDataMember]
	public bool IsValid => false;

	public bool IsValidAndNotExpiredAt(DateTime utcNow)
	{
		return false;
	}

	public bool Equals(AuthIdentityToken other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

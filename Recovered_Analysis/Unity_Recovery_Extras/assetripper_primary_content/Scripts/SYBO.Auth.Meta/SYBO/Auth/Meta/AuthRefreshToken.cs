using System;
using System.Runtime.Serialization;

namespace SYBO.Auth.Meta;

[Serializable]
[DataContract]
public struct AuthRefreshToken : IEquatable<AuthRefreshToken>
{
	public static readonly AuthRefreshToken Invalid;

	[DataMember]
	public string Token;

	[IgnoreDataMember]
	public bool IsValid => false;

	public bool Equals(AuthRefreshToken other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

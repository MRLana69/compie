using System;
using System.Runtime.Serialization;

namespace SYBO.Auth.Meta;

[Serializable]
[DataContract]
public struct AuthUser : IEquatable<AuthUser>
{
	public static readonly AuthUser Invalid;

	[DataMember]
	public string ID;

	[DataMember]
	public string Name;

	[DataMember]
	public string ProfilePictureUrl;

	[DataMember]
	public AuthUserLink[] Links;

	[IgnoreDataMember]
	public bool IsValid => false;

	[IgnoreDataMember]
	public bool IsAnonymous => false;

	public bool HasProvider(AuthProvider provider)
	{
		return false;
	}

	public AuthUserLink? GetProviderLink(AuthProvider provider)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public bool Equals(AuthUser other)
	{
		return false;
	}
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using System.Security.Principal;

namespace System.Security.Claims;

[Serializable]
public class ClaimsIdentity : IIdentity
{
	[NonSerialized]
	private byte[] m_userSerializationData;

	[NonSerialized]
	private List<Claim> m_instanceClaims;

	[NonSerialized]
	private Collection<IEnumerable<Claim>> m_externalClaims;

	[NonSerialized]
	private string m_nameType;

	[NonSerialized]
	private string m_roleType;

	[OptionalField]
	private string m_version;

	[OptionalField]
	private ClaimsIdentity m_actor;

	[OptionalField]
	private string m_authenticationType;

	[OptionalField]
	private object m_bootstrapContext;

	[OptionalField]
	private string m_label;

	[OptionalField]
	private string m_serializedNameType;

	[OptionalField]
	private string m_serializedRoleType;

	[OptionalField]
	private string m_serializedClaims;

	public virtual string AuthenticationType => null;

	public ClaimsIdentity Actor
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual IEnumerable<Claim> Claims => null;

	public virtual string Name => null;

	public ClaimsIdentity()
	{
	}

	public ClaimsIdentity(IEnumerable<Claim> claims)
	{
	}

	public ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType)
	{
	}

	internal ClaimsIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType, bool checkAuthType)
	{
	}

	protected ClaimsIdentity(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual ClaimsIdentity Clone()
	{
		return null;
	}

	private void SafeAddClaims(IEnumerable<Claim> claims)
	{
	}

	private void SafeAddClaim(Claim claim)
	{
	}

	public virtual Claim FindFirst(string type)
	{
		return null;
	}

	[OnSerializing]
	private void OnSerializingMethod(StreamingContext context)
	{
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
	}

	[OnDeserializing]
	private void OnDeserializingMethod(StreamingContext context)
	{
	}

	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	private void DeserializeClaims(string serializedClaims)
	{
	}

	private string SerializeClaims()
	{
		return null;
	}

	private bool IsCircular(ClaimsIdentity subject)
	{
		return false;
	}

	private void Deserialize(SerializationInfo info, StreamingContext context, bool useContext)
	{
	}
}

using System;
using System.Runtime.Serialization;

namespace SYBO.Tower;

[Serializable]
public class AddressablesVersion
{
	[DataMember]
	public string BuildIdentifier;

	[DataMember]
	public string ContentTag;
}

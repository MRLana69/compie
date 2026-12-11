using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Tower;

[Serializable]
public class ClientManifest : IValidatable
{
	[DataMember]
	public string Game;

	[DataMember]
	public string Secret;

	[DataMember]
	public string Version;

	[DataMember]
	public string Platform;

	[DataMember]
	public ManifestLifecycle Lifecycle;

	[DataMember]
	public string Gamedata;

	[DataMember]
	public List<AddressablesVersion> Addressables;

	[DataMember]
	public Dictionary<string, string> Services;

	[DataMember]
	public Dictionary<string, string> Metadata;

	public bool IsValid()
	{
		return false;
	}

	public string GetAddressablesContentTag(string buildId)
	{
		return null;
	}
}

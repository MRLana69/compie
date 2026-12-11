using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Tower;

[Serializable]
public class GamedataManifest : IValidatable
{
	[DataMember]
	public string Game;

	[DataMember]
	public string Spec;

	[DataMember]
	public string Version;

	[DataMember]
	public string _variant;

	[DataMember]
	public string _experiment;

	[DataMember]
	public Dictionary<string, GamedataManifestObject> Objects;

	[IgnoreDataMember]
	public string Variant => null;

	public bool IsValid()
	{
		return false;
	}
}

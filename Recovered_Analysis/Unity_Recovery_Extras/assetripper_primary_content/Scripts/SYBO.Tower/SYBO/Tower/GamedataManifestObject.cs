using System;
using System.Runtime.Serialization;

namespace SYBO.Tower;

[Serializable]
public class GamedataManifestObject : IEquatable<GamedataManifestObject>
{
	[DataMember]
	public string Filename;

	[DataMember]
	public string Key;

	public override string ToString()
	{
		return null;
	}

	bool IEquatable<GamedataManifestObject>.Equals(GamedataManifestObject other)
	{
		return false;
	}
}

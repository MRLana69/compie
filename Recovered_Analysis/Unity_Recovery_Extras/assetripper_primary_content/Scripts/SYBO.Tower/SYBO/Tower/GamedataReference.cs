using System;
using System.Runtime.Serialization;

namespace SYBO.Tower;

[Serializable]
public class GamedataReference : IEquatable<GamedataReference>
{
	[DataMember]
	public string Reference;

	[DataMember]
	public string Version;

	[DataMember]
	public string Branch;

	[DataMember]
	public DateTime LastModified;

	bool IEquatable<GamedataReference>.Equals(GamedataReference other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool Equals(GamedataReference a, GamedataReference b)
	{
		return false;
	}
}

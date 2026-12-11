using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class OperatingSystem : ICloneable, ISerializable
{
	private PlatformID _platform;

	private Version _version;

	private string _servicePack;

	public PlatformID Platform => PlatformID.Win32S;

	public Version Version => null;

	public string ServicePack => null;

	public OperatingSystem(PlatformID platform, Version version)
	{
	}

	private OperatingSystem(SerializationInfo information, StreamingContext context)
	{
	}

	public object Clone()
	{
		return null;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

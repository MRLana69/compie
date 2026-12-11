using System;

[Serializable]
public class MutableClientManifestOverride
{
	public string Game;

	public string Secret;

	public string Version;

	public string Platform;

	public string Lifecycle;

	public string GameData;

	public string AssetBundle;

	public bool IsEnabled => false;

	public MutableClientManifestOverride()
	{
	}

	public MutableClientManifestOverride(ClientManifestOverride other)
	{
	}

	public bool IsEqual(ClientManifestOverride other)
	{
		return false;
	}
}

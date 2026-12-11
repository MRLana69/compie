using SYBO.Core.Settings;

namespace SYBO.Tower;

public class DefaultTowerSettings : ISettingsMergable<DefaultTowerSettings>
{
	public string Game;

	public string Secret;

	public string Version;

	public DefaultTowerSettingsPlatform.Kind Platform;

	public string ForcedGamedataReference;

	public string PersistantPath;

	public string BuiltinPath;

	public string HostnameManifests;

	public string HostnameGamedata;

	public string HostnameGamedataReferences;

	public void MergeSettings(DefaultTowerSettings other)
	{
	}

	public ClientIdentifier MakeClientIdentifier()
	{
		return null;
	}

	public GamedataIdentifier MakeForcedGamedataIdentifier()
	{
		return null;
	}

	private static void Merge(ref string current, string other)
	{
	}

	private static void Merge(ref DefaultTowerSettingsPlatform.Kind current, DefaultTowerSettingsPlatform.Kind other)
	{
	}
}

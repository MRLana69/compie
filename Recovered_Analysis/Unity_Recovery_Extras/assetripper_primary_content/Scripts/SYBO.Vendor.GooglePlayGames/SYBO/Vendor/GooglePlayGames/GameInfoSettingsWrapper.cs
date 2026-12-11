namespace SYBO.Vendor.GooglePlayGames;

public class GameInfoSettingsWrapper
{
	public class GameInfoSettings
	{
		public string ApplicationID;

		public string WebClientId;

		public string NearbyConnectionServiceId;
	}

	private GameInfoSettings _info;

	private static GameInfoSettingsWrapper _instance;

	public string ApplicationID => null;

	public string WebClientId => null;

	public string NearbyConnectionServiceId => null;

	public static GameInfoSettingsWrapper Instance => null;

	private GameInfoSettingsWrapper()
	{
	}
}

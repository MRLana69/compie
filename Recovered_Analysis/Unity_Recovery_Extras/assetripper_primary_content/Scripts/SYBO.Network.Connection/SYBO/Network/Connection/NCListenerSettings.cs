using SYBO.Core.Settings;

namespace SYBO.Network.Connection;

internal class NCListenerSettings : ISettingsMergable<NCListenerSettings>
{
	public string PingHost;

	public int PingPort;

	public float PingTimeoutInSeconds;

	public float CheckIntervalInSeconds_NoConnection;

	public float MinCheckIntervalInSeconds_WithConnection;

	public float MaxCheckIntervalInSeconds_WithConnection;

	public float CheckInternetTaskDelayInSeconds;

	public bool UserRequestedCheckResetsSystem;

	public float Offline_SecondInternetCheckDelaySeconds;

	public void MergeSettings(NCListenerSettings other)
	{
	}

	private void EnsurePingHostFormat()
	{
	}
}

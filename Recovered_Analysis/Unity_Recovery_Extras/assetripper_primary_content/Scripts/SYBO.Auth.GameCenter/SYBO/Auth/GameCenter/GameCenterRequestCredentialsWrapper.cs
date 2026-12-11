namespace SYBO.Auth.GameCenter;

public struct GameCenterRequestCredentialsWrapper
{
	public string PlayerId;

	public string PlayerName;

	public string PublicKeyUrl;

	public string Salt;

	public string Signature;

	public ulong Timestamp;

	public string Error;
}

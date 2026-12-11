using System;

namespace SYBO.Auth.GameCenter;

[Serializable]
public class GameCenterCredentials
{
	public string PlayerId;

	public string PlayerName;

	public string PublicKeyUrl;

	public string Salt;

	public string Signature;

	public ulong Timestamp;
}

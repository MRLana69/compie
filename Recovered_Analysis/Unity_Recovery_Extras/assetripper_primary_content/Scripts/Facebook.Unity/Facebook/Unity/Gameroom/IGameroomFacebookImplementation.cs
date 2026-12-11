namespace Facebook.Unity.Gameroom;

internal interface IGameroomFacebookImplementation : IFacebook, IFacebookResultHandler
{
	bool HaveReceivedPipeResponse();

	string GetPipeResponse(string callbackId);
}

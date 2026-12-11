using System;

public class FreeStuffFBManager
{
	private static bool _facebookLoginRunning;

	private static FreeStuffFBManager _instance;

	public Action setButtonToActiveState;

	public Action setButtonToLoadingState;

	public static FreeStuffFBManager instance => null;

	public void FacebookLoginClicked()
	{
	}

	private void FacebookStatusChanged(bool success)
	{
	}

	private void OnFacebookLoginResult(bool loggedIn)
	{
	}

	private static void QueueFacebookFailSlideIn(Action onFinishCallback)
	{
	}

	private void OnFailSlideInFinish()
	{
	}
}

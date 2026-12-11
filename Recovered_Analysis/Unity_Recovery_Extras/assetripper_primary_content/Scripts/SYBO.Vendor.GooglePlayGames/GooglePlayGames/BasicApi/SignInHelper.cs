namespace GooglePlayGames.BasicApi;

public class SignInHelper
{
	private static int True;

	private static int False;

	public static SignInStatus ToSignInStatus(int code)
	{
		return SignInStatus.Success;
	}

	public static void SetPromptUiSignIn(bool value)
	{
	}

	public static bool ShouldPromptUiSignIn()
	{
		return false;
	}
}

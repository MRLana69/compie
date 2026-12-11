namespace Kiloo.Google.Internal
{
	internal class GoogleSignInBridgeFactory
	{
		public static bool isPlatformSupported => false;

		public static IGoogleSignInBridge Create()
		{
			return null;
		}
	}
}

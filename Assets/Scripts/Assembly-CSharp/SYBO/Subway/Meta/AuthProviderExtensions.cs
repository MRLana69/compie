using SYBO.Auth.Meta;

namespace SYBO.Subway.Meta
{
	public static class AuthProviderExtensions
	{
		public static SocialProviderID ToLegacySocialProviderId(this AuthProvider authProvider)
		{
			return SocialProviderID.None;
		}

		public static AuthProvider ToAuthProvider(this SocialProviderID id)
		{
			return default;
		}
	}
}

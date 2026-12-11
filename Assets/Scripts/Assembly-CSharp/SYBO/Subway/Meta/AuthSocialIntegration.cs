using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class AuthSocialIntegration
	{
		private Dictionary<string, SocialProvider> _providers;

		private Log _logger;

		public AuthSocialIntegration(Log logger)
		{
		}

		public Task InitializeProviders()
		{
			return null;
		}

		public void UpdateUserContent()
		{
		}

		public SocialProvider GetSocialProvider(AuthProvider authProvider)
		{
			return null;
		}

		public bool IsProviderAllowed(AuthProvider authProvider)
		{
			return false;
		}

		public List<SocialProvider> GetAllowedProviders()
		{
			return null;
		}
	}
}

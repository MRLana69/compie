using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class AuthenticationBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "AuthenticationBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

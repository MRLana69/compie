using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Subway.Bootstraps;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class UserAttributionBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "UserAttributionBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

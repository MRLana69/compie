using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class NotifyProfileLoadedBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "NotifyProfileLoadedBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

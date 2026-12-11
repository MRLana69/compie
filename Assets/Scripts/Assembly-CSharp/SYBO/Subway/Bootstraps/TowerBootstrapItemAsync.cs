using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class TowerBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "TowerBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

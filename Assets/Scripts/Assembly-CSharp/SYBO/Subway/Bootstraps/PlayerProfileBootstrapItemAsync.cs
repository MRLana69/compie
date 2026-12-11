using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class PlayerProfileBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "PlayerProfileBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

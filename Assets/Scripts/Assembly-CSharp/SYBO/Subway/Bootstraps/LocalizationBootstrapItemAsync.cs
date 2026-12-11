using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class LocalizationBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "LocalizationBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

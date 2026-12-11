using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class EnvironmentsBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "EnvironmentsBootsrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

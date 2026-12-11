using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class SynchronizationBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "SynchronizationBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

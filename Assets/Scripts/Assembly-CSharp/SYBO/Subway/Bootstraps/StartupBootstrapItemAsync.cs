using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Core.Logging;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class StartupBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "StartupBootstrapItemAsync";

		public override void Initialize(Log logger)
		{
		}

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

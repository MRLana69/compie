using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class FirebaseBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "FirebaseBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

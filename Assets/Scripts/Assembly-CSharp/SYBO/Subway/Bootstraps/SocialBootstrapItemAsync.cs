using System.Threading.Tasks;
using SYBO.Common;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class SocialBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "SocialBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

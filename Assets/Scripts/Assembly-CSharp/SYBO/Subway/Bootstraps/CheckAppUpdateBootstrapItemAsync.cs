using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class CheckAppUpdateBootstrapItemAsync : BootstrapItemAsync
	{
		[SerializeField]
		private ViewConfig _updateAppView;

		private const string MenuName = "CheckAppUpdateBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class WaitForFirstRouteGenerationBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "WaitForFirstRouteGenerationBootstrapItemAsync";

		private const int LoadStepWaitTimeInMilis = 300;

		private const float Step = 0.05f;

		[SerializeField]
		private EventChannelBool _uiDropdownsAllowedEvent;

		private ThemeSystem _themeSystem;

		public override void Initialize(Log logger)
		{
		}

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}

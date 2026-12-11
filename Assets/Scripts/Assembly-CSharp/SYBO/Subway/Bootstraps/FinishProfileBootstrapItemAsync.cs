using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Subway.Analytics;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class FinishProfileBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "FinishProfileBootstrapItemAsync";

		private const string FreshInstallKey = "freshInstall";

		private const string DateOfInstallKey = "dateOfInstall";

		[SerializeField]
		private AnalyticsEventController _analyticsEventController;

		private SaveGameTransferEvent _saveGameTransferEvent;

		protected override Task RefreshImplementation()
		{
			return null;
		}

		private void SendMigrationSuccessEvent()
		{
		}
	}
}

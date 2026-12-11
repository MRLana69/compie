using System.Threading.Tasks;
using SYBO.Ads.Data;
using SYBO.Common;
using SYBO.Subway.Analytics;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class AdManagerBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "AdManagerBootstrapItemAsync";

		private const string AccountLifetimeUserKey = "accountLifetime";

		private const string CoppaAppIdForceFlagKey = "force_coppa_only";

		private AdImpressionDataEvent _adImpressionEvent;

		private AdLoadingTimeDataEvent _adLoadingTimeEvent;

		protected override Task RefreshImplementation()
		{
			return null;
		}

		private void OnImpressionData(ImpressionData data)
		{
		}

		private void OnRewardedAdLoaded(long timeMs)
		{
		}

		private void OnAnyAdClosed()
		{
		}

		private void OnAnyAdOpened()
		{
		}
	}
}

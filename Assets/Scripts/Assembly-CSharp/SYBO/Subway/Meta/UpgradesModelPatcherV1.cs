namespace SYBO.Subway.Meta
{
	public class UpgradesModelPatcherV1 : ModelPatcher<UpgradesModel>
	{
		private const string LegacyCoinDoubler = "coin_doubler";

		private const string CurrentCoinDoubler = "doubleCoins";

		protected override void ApplyPatchesInner(UpgradesModel model)
		{
		}
	}
}

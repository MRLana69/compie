namespace Info
{
	public class SellableConsumable
	{
		public static readonly SellableConsumable headstart;

		public static readonly SellableConsumable scorebooster;

		public static readonly SellableConsumable hoverboard;

		public UpgradeType upgradeType { get; private set; }

		public int price { get; private set; }

		public string spriteName { get; private set; }

		public string header { get; private set; }

		public string description { get; private set; }

		private SellableConsumable(UpgradeType upgradeType, int price, string spriteName, string header, string description)
		{
		}
	}
}

namespace SYBO.Subway.Coins
{
	public class CoinStats
	{
		public static CoinStats New;

		public static CoinStats Old;

		public int CreatedCoins { get; private set; }

		public int DestroyedCoins { get; private set; }

		public int ActivatedCoins { get; private set; }

		public int DeactivatedCoins { get; private set; }

		public int ActivatedSpawnPoints { get; private set; }

		public int DeactivatedSpawnPoints { get; private set; }

		public int DynamicCoinSpawns { get; private set; }

		public int DynamicCoinDespawns { get; private set; }

		public void NotifyCoinCreated()
		{
		}

		public void NotifyCoinDestroyed()
		{
		}

		public void NotifyCoinActivated()
		{
		}

		public void NotifyCoinDeactivated()
		{
		}

		public void NotifySpawnPointActivated(int coins)
		{
		}

		public void NotifySpawnPointDeactivated(int coins)
		{
		}

		public void NotifyDynamicCoinSpawned()
		{
		}

		public void NotifyDynamicCoinsDespawned(int coins)
		{
		}
	}
}

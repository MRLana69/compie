namespace Info
{
	public class Upgrade
	{
		public string name;

		public string nameTwoLines;

		public string description;

		public string mysteryBoxDescription;

		public int numberOfTiers;

		public float speed;

		public float landSpeed;

		public int spawnProbability;

		public PurchaseData.UnlockType priceType;

		public string iconNameIngame;

		public string iconNameMenu;

		public int weight;

		public float[] durations { private get; set; }

		public int[] prices { private get; set; }

		public string GetName()
		{
			return null;
		}

		public int GetPriceToIncreaseTier(int tier)
		{
			return 0;
		}

		public float GetDuration(int tier)
		{
			return 0f;
		}
	}
}

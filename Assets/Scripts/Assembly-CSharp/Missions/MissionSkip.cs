namespace Missions
{
	public class MissionSkip
	{
		public string name { get; private set; }

		public int rawPrice { get; private set; }

		public int priceIncrease { get; private set; }

		public MissionSkip(string name, int rawPrice, int priceIncrease)
		{
		}

		public int GetPrice()
		{
			return 0;
		}
	}
}

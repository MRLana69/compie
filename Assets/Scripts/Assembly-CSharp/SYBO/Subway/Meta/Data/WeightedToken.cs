namespace SYBO.Subway.Meta.Data
{
	public struct WeightedToken : IWeightedElement
	{
		public string ID;

		public int Weight { get; private set; }

		public WeightedToken(string id, int weight)
		{
			ID = null;
			Weight = 0;
		}
	}
}

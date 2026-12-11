namespace SYBO.Subway.Meta.Data;

public struct WeightedToken : IWeightedElement
{
	public string ID = null;

	public int Weight { get; private set; } = 0;

	public WeightedToken(string id, int weight)
	{
	}
}

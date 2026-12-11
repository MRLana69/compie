namespace SYBO.Subway.Meta
{
	public interface INonConsumableItem
	{
		string ID { get; }

		bool IsOwned { get; }

		ItemAvailability Availability { get; }
	}
}

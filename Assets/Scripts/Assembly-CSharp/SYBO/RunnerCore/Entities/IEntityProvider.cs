namespace SYBO.RunnerCore.Entities
{
	public interface IEntityProvider
	{
		EntityType EntityType { get; }

		CollisionDirectionForEntity CollisionDirections { get; }
	}
}

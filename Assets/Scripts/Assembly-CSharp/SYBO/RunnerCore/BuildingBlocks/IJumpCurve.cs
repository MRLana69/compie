namespace SYBO.RunnerCore.BuildingBlocks
{
	public interface IJumpCurve
	{
		float Speed { get; }

		float Height { get; }

		float EndOffsetY { get; }
	}
}

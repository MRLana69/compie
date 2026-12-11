namespace SYBO.RunnerCore.Character
{
	public interface IMovementAbility
	{
		float MinSpeedAddition { get; }

		float MaxSpeedAddition { get; }

		float Gravity { get; }

		float GravityMultiplier { get; }

		bool MinSpeedAdditionOn { get; }

		bool MaxSpeedAdditionOn { get; }

		bool GravityOn { get; }

		bool GravityMultiplierOn { get; }
	}
}

namespace SYBO.RunnerCore.Character
{
	public interface ILaneChangeAbility
	{
		float LaneChangeDuration { get; }

		bool LaneChangeDurationOn { get; }
	}
}

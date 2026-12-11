namespace SYBO.RunnerCore.Character
{
	public class LaneChangeAbilityInstance : CharacterAbilityInstance, ILaneChangeAbility
	{
		public bool LaneChangeDurationOn { get; private set; }

		public float LaneChangeDuration { get; private set; }

		public LaneChangeAbilityInstance(LaneChangeAbility abilityBlueprint)
			: base(null)
		{
		}

		public LaneChangeAbilityInstance(float duration, bool on, string id)
			: base(null)
		{
		}

		private void Initialize(float duration, bool on)
		{
		}
	}
}

namespace SYBO.RunnerCore.Character
{
	public class RollAbilityInstance : CharacterAbilityInstance, IRollAbility
	{
		public float DiveSpeed { get; private set; }

		public bool DiveSpeedOn { get; private set; }

		public RollAbilityInstance(RollAbility rollAbility)
			: base(null)
		{
		}

		public RollAbilityInstance(float diveSpeed, bool diveSpeedOn, string id)
			: base(null)
		{
		}

		private void Initialize(float diveSpeed, bool diveSpeedOn)
		{
		}
	}
}

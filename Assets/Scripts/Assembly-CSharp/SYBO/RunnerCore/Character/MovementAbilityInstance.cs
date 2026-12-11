namespace SYBO.RunnerCore.Character
{
	public class MovementAbilityInstance : CharacterAbilityInstance, IMovementAbility
	{
		private float _minSpeedAddition;

		private float _maxSpeedAddition;

		private float _t;

		public float MinSpeedAddition => 0f;

		public bool MinSpeedAdditionOn { get; private set; }

		public float MaxSpeedAddition => 0f;

		public bool MaxSpeedAdditionOn { get; private set; }

		public float Gravity { get; private set; }

		public bool GravityOn { get; private set; }

		public float GravityMultiplier { get; private set; }

		public bool GravityMultiplierOn { get; private set; }

		public MovementAbilityInstance(MovementAbility movementAbility)
			: base(null)
		{
		}

		public MovementAbilityInstance(float minSpeedAddition, bool minSpeedAdditionOn, float maxSpeedAddition, bool maxSpeedAdditionOn, float gravity, bool gravityOn, float gravityMultiplier, bool gravityMultiplierOn, string id)
			: base(null)
		{
		}

		private void Initialize(float minSpeedAddition, bool minSpeedAdditionOn, float maxSpeedAddition, bool maxSpeedAdditionOn, float gravity, bool gravityOn, float gravityMultiplier, bool gravityMultiplierOn)
		{
		}

		public void SetT(float t)
		{
		}
	}
}

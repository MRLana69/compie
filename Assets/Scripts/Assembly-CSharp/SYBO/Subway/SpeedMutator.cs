using SYBO.RunnerCore.Character;

namespace SYBO.Subway
{
	public class SpeedMutator : Mutator
	{
		private readonly float _minAddition;

		private readonly float _maxAddition;

		private readonly float _startT;

		private MainCharacterSystem _mainCharacterSystem;

		private MovementAbilityInstance _ability;

		public SpeedMutator(string id, float min, float max, float startT)
			: base(null)
		{
		}

		public override void OnEnable()
		{
		}

		public override void OnDisable()
		{
		}
	}
}

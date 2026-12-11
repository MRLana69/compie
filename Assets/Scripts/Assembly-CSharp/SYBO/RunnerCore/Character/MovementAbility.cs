using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[CreateAssetMenu]
	public class MovementAbility : CharacterAbilityBlueprint, IMovementAbility
	{
		[SerializeField]
		private ToggleFloat _minSpeedAddition;

		[SerializeField]
		private ToggleFloat _maxSpeedAddition;

		[SerializeField]
		private ToggleFloat _gravity;

		[SerializeField]
		private ToggleFloat _gravityMultiplier;

		public bool MinSpeedAdditionOn => false;

		public bool MaxSpeedAdditionOn => false;

		public bool GravityOn => false;

		public bool GravityMultiplierOn => false;

		public float MinSpeedAddition => 0f;

		public float MaxSpeedAddition => 0f;

		public float Gravity => 0f;

		public float GravityMultiplier => 0f;
	}
}

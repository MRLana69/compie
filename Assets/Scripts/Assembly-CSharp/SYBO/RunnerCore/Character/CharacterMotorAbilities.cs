using System.Collections.Generic;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CharacterMotorAbilities : MonoBehaviour
	{
		[SerializeField]
		private CollisionAbility _shrinkAbility;

		[SerializeField]
		private RollAbility _fastDiveAbility;

		private Dictionary<string, ICharacterAbility> _abilities;

		private CharacterMotorConfig _config;

		private List<IMovementAbility> _movementAbilities;

		private List<IJumpAbility> _jumpAbilities;

		private List<ILaneChangeAbility> _laneChangeAbilities;

		private List<ICollisionAbility> _collisionAbilities;

		private List<IRollAbility> _rollAbilities;

		public ICharacterAbility ShrinkAbility => null;

		public ICharacterAbility FastDiveAbility => null;

		public float MinSpeed => 0f;

		public float MaxSpeed => 0f;

		public float Gravity => 0f;

		public float JumpHeight => 0f;

		public float AirJumpHeight => 0f;

		public int JumpLimit => 0;

		public AnimationCurve JumpCurveOverride => null;

		public float LaneChangeDuration => 0f;

		public float ColliderHeight => 0f;

		public bool NoLowerCollision => false;

		public bool NoCornerCollision => false;

		public float DiveSpeed => 0f;

		public float RollDuration => 0f;

		public T AddAbility<T>(T ability, bool process = true) where T : ICharacterAbility
		{
			return default;
		}

		public T GetAbility<T>(string id) where T : ICharacterAbility
		{
			return default;
		}

		public void ProcessAbilities(CharacterMotorConfig config)
		{
		}

		private void HandleAbility<T>(T ability, List<T> list)
		{
		}

		private void AbilityUserCountChanged(int userCount)
		{
		}

		private void Start()
		{
		}
	}
}

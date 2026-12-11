using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	[CreateAssetMenu]
	public class CollisionAbility : CharacterAbilityBlueprint
	{
		[SerializeField]
		private ToggleFloat _colliderHeight;

		[SerializeField]
		private ToggleFloat _colliderHeightMultiplier;

		[SerializeField]
		private ToggleBool _noLowerCollision;

		[SerializeField]
		private ToggleBool _noCornerCollision;

		public ToggleFloat ColliderHeight => null;

		public ToggleFloat ColliderHeightMultiplier => null;

		public ToggleBool NoLowerCollision => null;

		public ToggleBool NoCornerCollision => null;
	}
}

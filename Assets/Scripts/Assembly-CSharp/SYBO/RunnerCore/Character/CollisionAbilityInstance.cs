namespace SYBO.RunnerCore.Character
{
	public class CollisionAbilityInstance : CharacterAbilityInstance, ICollisionAbility
	{
		public float ColliderHeight { get; private set; }

		public bool ColliderHeightOn { get; private set; }

		public float ColliderHeightMultiplier { get; private set; }

		public bool ColliderHeightMultiplierOn { get; private set; }

		public bool NoLowerCollision { get; private set; }

		public bool NoLowerCollisionOn { get; private set; }

		public bool NoCornerCollision { get; private set; }

		public bool NoCornerCollisionOn { get; private set; }

		public CollisionAbilityInstance(CollisionAbility abilityBlueprint)
			: base(null)
		{
		}

		public CollisionAbilityInstance(float colliderHeight, bool colliderHeightOn, float colliderHeightMultiplier, bool colliderHeightMultiplierOn, bool noLowerCollision, bool noLowerCollisionOn, bool noCornerCollision, bool noCornerCollisionOn, string abilityId)
			: base(null)
		{
		}

		private void Initialize(float colliderHeight, bool colliderHeightOn, float colliderHeightMultiplier, bool colliderHeightMultiplierOn, bool noLowerCollision, bool noLowerCollisionOn, bool noCornerCollision, bool noCornerCollisionOn)
		{
		}
	}
}

namespace SYBO.RunnerCore.Character
{
	public interface ICollisionAbility
	{
		float ColliderHeight { get; }

		bool ColliderHeightOn { get; }

		float ColliderHeightMultiplier { get; }

		bool ColliderHeightMultiplierOn { get; }

		bool NoLowerCollision { get; }

		bool NoLowerCollisionOn { get; }

		bool NoCornerCollision { get; }

		bool NoCornerCollisionOn { get; }
	}
}

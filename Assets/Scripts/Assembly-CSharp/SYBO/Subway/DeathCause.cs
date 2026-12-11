using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Entities;

namespace SYBO.Subway
{
	public struct DeathCause
	{
		public DeathCauseType Type;

		public HorizontalImpactType HorizontalImpact;

		public VerticalImpactType VerticalImpact;

		public EntityType EntityType;

		public Block Block;

		public bool WasStumbling;

		public DeathAnimationSet DeathAnimation;

		public DeathCause(DeathCauseType type, EntityType entity, HorizontalImpactType horizontalImpact = HorizontalImpactType.Frontal, VerticalImpactType verticalImpact = VerticalImpactType.Center, Block block = null, DeathAnimationSet animations = null)
		{
			Type = DeathCauseType.Unknown;
			HorizontalImpact = HorizontalImpactType.Left;
			VerticalImpact = VerticalImpactType.Head;
			EntityType = null;
			Block = null;
			WasStumbling = false;
			DeathAnimation = null;
		}

		public static DeathCause FromCollisionEventData(CharacterMotorEvents.CollisionEventData eventData)
		{
			return default;
		}

		public override string ToString()
		{
			return null;
		}
	}
}

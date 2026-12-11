using SYBO.RunnerCore.BuildingBlocks;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Entities;

namespace SYBO.Subway;

public struct DeathCause(DeathCauseType type, EntityType entity, HorizontalImpactType horizontalImpact = HorizontalImpactType.Frontal, VerticalImpactType verticalImpact = VerticalImpactType.Center, Block block = null, DeathAnimationSet animations = null)
{
	public DeathCauseType Type = DeathCauseType.Unknown;

	public HorizontalImpactType HorizontalImpact = HorizontalImpactType.Left;

	public VerticalImpactType VerticalImpact = VerticalImpactType.Head;

	public EntityType EntityType = null;

	public Block Block = null;

	public bool WasStumbling = false;

	public DeathAnimationSet DeathAnimation = null;

	public static DeathCause FromCollisionEventData(CharacterMotorEvents.CollisionEventData eventData)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}

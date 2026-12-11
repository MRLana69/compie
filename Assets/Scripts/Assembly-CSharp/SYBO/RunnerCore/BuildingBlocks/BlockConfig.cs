using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class BlockConfig : ScriptableObject
	{
		public BlockColliderType ColliderType;

		public bool GenerateThinCollider;

		public bool IsClimbable;

		public bool UseBlockModel;

		public bool ShouldClearOnRevive;

		[SerializeField]
		private float _speedModifier;

		[SerializeField]
		private int _changeLaneSpeedModifier;

		public float SpeedModifier => 0f;

		public float LaneChangeSpeedModifier => 0f;
	}
}

using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[CreateAssetMenu]
	public class BlockAssetType : ThemedAssetType
	{
		public Vector3i Size;

		public BlockColliderType ColliderType;

		public BlockConfig Config;
	}
}

using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class BlockCollider : MonoBehaviour
	{
		private const float KThinColliderHeight = 14f;

		private BoxCollider boxCollider;

		public Block Block { get; private set; }

		public float FrontalTopEdgeY => 0f;

		public void Initialize(Block owner)
		{
		}

		public static Bounds ComputeBoxBounds(Vector3 plateauOrigin, Vector3i cellSpan)
		{
			return default;
		}

		private Bounds ComputeThinBoxBounds(Vector3 plateauOrigin)
		{
			return default;
		}

		private void MakeRampCollider(Vector3i cellSpan, GameObject colliderGO)
		{
		}

		private void MakeReverseRampCollider(Vector3i cellSpan, GameObject colliderGO)
		{
		}

		public float DistanceToTopEdge(float worldY)
		{
			return 0f;
		}
	}
}

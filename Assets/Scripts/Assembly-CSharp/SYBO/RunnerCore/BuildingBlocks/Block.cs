using SYBO.Common;
using SYBO.Components.Utilities.Attributes;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class Block : MonoBehaviour, ICellMirrorable, IPreviewable, IMirrorableCallback
	{
		[SerializeField]
		private Vector3i _size;

		[SerializeField]
		private int _visualVariant;

		[SerializeField]
		[EmbedEditor]
		private BlockConfig _config;

		[SerializeField]
		[InspectorReadOnly]
		private BlockAssetType _assetType;

		private bool _hasRevivePlacementOverride;

		private ChunkBoundarySlot.SideType _side;

		public BlockAssetType AssetType => null;

		public BlockColliderType ColliderType => BlockColliderType.Box;

		public bool GenerateThinCollider => false;

		public Vector3i CellSize => default;

		public Chunk Parent { get; private set; }

		public bool UseBlockModel => false;

		public bool IsClimbable => false;

		public BlockConfig Config
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int VisualVariant => 0;

		int ICellMirrorable.MirrorCellWidth => 0;

		Bounds IPreviewable.WorldBounds => default;

		GameObject IPreviewable.gameObject => null;

		public void Initialize(Chunk parent)
		{
		}

		public static Block MakeInvisibleBoundaryCollider(Chunk parent, Vector3i offset, int depth, ChunkBoundarySlot.SideType side)
		{
			return null;
		}

		public Vector3 GetRevivePosition(Vector3 position)
		{
			return default;
		}

		public void Spawn()
		{
		}

		public void Despawn()
		{
		}

		void IMirrorableCallback.MirrorCallback()
		{
		}

		private void Reset()
		{
		}

		private void OnDrawGizmos()
		{
		}

		void IPreviewable.DrawPreview(PreviewDrawProperties properties)
		{
		}
	}
}

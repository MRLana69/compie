using System;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class ChunkAssetPlacer : MonoBehaviour, IPreviewable
	{
		[SerializeField]
		private ThemedAssetType _assetType;

		[SerializeField]
		private int _visualVariant;

		public Action OnAssetSpawned;

		public ThemedAssetType AssetType => null;

		public int VisualVariant
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Bounds WorldBounds => default;

		GameObject IPreviewable.gameObject => null;

		public void AlertOnAssetSpawned()
		{
		}

		private void OnDrawGizmos()
		{
		}

		public void DrawPreview(PreviewDrawProperties properties)
		{
		}
	}
}

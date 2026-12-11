using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MeshBoardPreview : MeshPreview<BoardUpgradeIdentifier>
	{
		[SerializeField]
		private HoverboardRenderImage _renderImage;

		protected override IContentRenderImage RenderImage => null;

		public override void SetData(BoardUpgradeIdentifier board)
		{
		}
	}
}

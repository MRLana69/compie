using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MeshCharacterPreview : MeshPreview<CharacterOutfitIdentifier>
	{
		[SerializeField]
		private CharacterRenderImage _renderImage;

		protected override IContentRenderImage RenderImage => null;

		public override void SetData(CharacterOutfitIdentifier character)
		{
		}
	}
}

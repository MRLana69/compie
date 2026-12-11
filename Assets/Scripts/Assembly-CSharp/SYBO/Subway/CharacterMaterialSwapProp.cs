using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterMaterialSwapProp : CharacterAnimationProp
	{
		[SerializeField]
		private Texture[] _replacementTextures;

		[SerializeField]
		private CharacterGraphicsRendererFlag _flags;

		private bool _isSwapped;

		private TextureSetObject _textureSetObject;

		public void SetTextureTo(int index)
		{
		}

		public void SetTextureDefault()
		{
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class TextureSetObject
	{
		public CharacterGraphicsRendererFlag Flags;

		private Dictionary<CharacterGraphicsRendererFlag, Material[]> _originalMaterials;

		private Dictionary<CharacterGraphicsRendererFlag, Texture[]> _originalTextures;

		private List<Material> _clonedMaterials;

		public void Restore(SkinnedMeshRenderer renderer, CharacterGraphicsRendererFlag flag)
		{
		}

		public void AddTextureReplacement(int index, CharacterGraphicsRendererFlag flag, Material mat)
		{
		}

		public void AddMaterialRelacement(int index, CharacterGraphicsRendererFlag flag, Material mat, Material clone)
		{
		}

		public void Create(CharacterGraphicsRendererFlag flag, int length)
		{
		}
	}
}

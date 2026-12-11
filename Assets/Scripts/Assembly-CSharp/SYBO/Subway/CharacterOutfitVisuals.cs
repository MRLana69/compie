using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class CharacterOutfitVisuals
	{
		public Material Material;

		public Mesh HeadMesh;

		public Mesh MainMesh;

		public ToggleMesh ExtraMesh;

		public static CharacterOutfitVisuals GetOverriddenVisuals(CharacterOutfitVisuals baseVisuals, CharacterOutfitVisuals overrides)
		{
			return null;
		}
	}
}

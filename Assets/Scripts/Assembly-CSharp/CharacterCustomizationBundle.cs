using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCustomizationBundle : MonoBehaviour
{
	[Serializable]
	public struct CharacterMaterialInfo
	{
		[SerializeField]
		public string TextureName;

		[SerializeField]
		public CharacterMaterial.CharacterMaterialShaderType ShaderType;

		public CharacterMaterialInfo(string textureName, CharacterMaterial.CharacterMaterialShaderType shaderType)
		{
			TextureName = null;
			ShaderType = CharacterMaterial.CharacterMaterialShaderType.Default;
		}
	}

	[Serializable]
	public class OutfitInfo
	{
		[SerializeField]
		public CharacterMaterialInfo MainMaterialInfo;

		[SerializeField]
		public CharacterMaterialInfo[] ExtraMaterialInfo;

		public Mesh MainMesh;

		public Mesh ExtraMesh;

		public GameObject SpecialAsset;

		public string SpecialAssetsName;

		public List<string> ExcludedAnimationsNames;

		public AnimationEnumString HighscoreAnimationName;
	}

	[Serializable]
	public class AnimationEnumString
	{
		public const string ValueFieldName = "Value";

		public string Value;
	}

	[SerializeField]
	private OutfitInfo _outfit;

	public OutfitInfo Outfit => null;
}

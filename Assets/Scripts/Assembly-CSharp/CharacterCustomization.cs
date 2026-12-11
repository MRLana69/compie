using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCustomization : MonoBehaviour
{
	private Texture2D gradient;

	private SkinnedMeshRenderer outfitRenderer;

	private List<GameObject> specialAssets;

	private List<Material> customMaterials;

	private List<Material> headMaterials;

	private List<Material> cachedMaterials;

	private CharacterCustomizationBundle _characterCustomizationBundle;

	public SkinnedMeshRenderer OutfitRenderer => null;

	public CharacterCustomizationBundle.OutfitInfo OutfitInfo => null;

	private void DeleteSpecialAssets()
	{
	}

	public void Customize(string name, int customizedVersion, SkinnedMeshRenderer model, SkinnedMeshRenderer outfitMesh, SkinnedMeshRenderer headMesh, CharacterRig characterRig, bool useSpecialAsset, bool deleteSpecialAsset, bool forceLOD0, bool asynchronous, Action onSuccess)
	{
	}

	private void BuildProp(CharacterCustomizationBundle.OutfitInfo outfitInfo, CharacterRig characterRig, bool useSpecialAsset, bool deleteSpecialAsset)
	{
	}

	private void DestroyMaterials()
	{
	}

	private void OnDestroy()
	{
	}
}

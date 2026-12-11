using System.Collections.Generic;
using UnityEngine;

namespace TMPro;

public struct MaterialReference(int index, TMP_FontAsset fontAsset, TMP_SpriteAsset spriteAsset, Material material, float padding)
{
	public int index = 0;

	public TMP_FontAsset fontAsset = null;

	public TMP_SpriteAsset spriteAsset = null;

	public Material material = null;

	public bool isDefaultMaterial = false;

	public bool isFallbackMaterial = false;

	public Material fallbackMaterial = null;

	public float padding = 0f;

	public int referenceCount = 0;

	public static bool Contains(MaterialReference[] materialReferences, TMP_FontAsset fontAsset)
	{
		return false;
	}

	public static int AddMaterialReference(Material material, TMP_FontAsset fontAsset, ref MaterialReference[] materialReferences, Dictionary<int, int> materialReferenceIndexLookup)
	{
		return 0;
	}

	public static int AddMaterialReference(Material material, TMP_SpriteAsset spriteAsset, ref MaterialReference[] materialReferences, Dictionary<int, int> materialReferenceIndexLookup)
	{
		return 0;
	}
}

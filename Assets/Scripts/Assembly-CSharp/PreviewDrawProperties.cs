using UnityEngine;

public class PreviewDrawProperties
{
	public Theme CurrentTheme;

	public Camera Camera;

	public bool DrawAssetVariant(ThemedAssetType type, Transform parent, int variant)
	{
		return false;
	}

	public bool DrawAsset(ThemedAssetType type, Transform parent)
	{
		return false;
	}
}

using System;

namespace TMPro;

[Serializable]
public struct FontAssetCreationSettings
{
	public string sourceFontFileName = null;

	public string sourceFontFileGUID = null;

	public int pointSizeSamplingMode = 0;

	public int pointSize = 0;

	public int padding = 0;

	public int packingMode = 0;

	public int atlasWidth = 0;

	public int atlasHeight = 0;

	public int characterSetSelectionMode = 0;

	public string characterSequence = null;

	public string referencedFontAssetGUID = null;

	public string referencedTextAssetGUID = null;

	public int fontStyle = 0;

	public float fontStyleModifier = 0f;

	public int renderMode = 0;

	public bool includeFontFeatures = false;

	internal FontAssetCreationSettings(string sourceFontFileGUID, int pointSize, int pointSizeSamplingMode, int padding, int packingMode, int atlasWidth, int atlasHeight, int characterSelectionMode, string characterSet, int renderMode)
	{
	}
}

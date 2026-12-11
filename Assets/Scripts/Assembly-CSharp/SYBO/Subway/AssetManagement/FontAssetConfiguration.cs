using SYBO.Common;
using TMPro;
using UnityEngine;

namespace SYBO.Subway.AssetManagement
{
	[EasyScriptableObject]
	public class FontAssetConfiguration : ScriptableObject
	{
		public TMP_FontAsset[] TMP_FontAssets;

		public Font[] Font;
	}
}

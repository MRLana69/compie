using UnityEngine;

namespace SYBO.Subway.Common
{
	public class AssetTag : MonoBehaviour
	{
		[SerializeField]
		private AssetTagThemeUsage _themeUsage;

		public AssetTagThemeUsage ThemeUsage => AssetTagThemeUsage.None;

		public bool HasTag(AssetTagThemeUsage themeTags)
		{
			return false;
		}

		public void AddTags(AssetTagThemeUsage themeTags)
		{
		}

		public void ClearTags(AssetTagThemeUsage themeTags)
		{
		}
	}
}

using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class ShadowThemeController : CacheBehavior
	{
		[SerializeField]
		private Material _defaultMaterial;

		[SerializeField]
		private ShadowEffectController _shadowController;

		private void Awake()
		{
		}

		private void OnThemeLoaded(ThemeConfig theme)
		{
		}

		private void OnDestroy()
		{
		}
	}
}

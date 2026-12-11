using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class BackgroundLayerObject : CacheBehavior
	{
		[SerializeField]
		private Renderer _renderer;

		public Bounds CachedBounds { get; private set; }

		private void Awake()
		{
		}

		public Bounds GetBounds()
		{
			return default;
		}

		public void SetMaterial(Material material)
		{
		}
	}
}

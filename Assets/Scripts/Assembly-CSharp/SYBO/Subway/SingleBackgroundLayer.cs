using UnityEngine;

namespace SYBO.Subway
{
	public class SingleBackgroundLayer : BackgroundLayerController
	{
		private BackgroundLayerObject _visible;

		private BackgroundLayerObject _visibleDepth;

		public SingleBackgroundLayer(Transform parent, BackgroundLayer layerConfig, Material baseMaterial)
			: base(null, null, null)
		{
		}

		protected override void Prepare_Internal()
		{
		}

		protected override void OnSkylineToBack()
		{
		}

		public override void Update(float delta)
		{
		}
	}
}
